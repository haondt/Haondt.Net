using Haondt.Core.Extensions;
using Haondt.Web.Components;
using Haondt.Web.Core.Attributes;
using Haondt.Web.Core.Extensions;
using Haondt.Web.Core.Http;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Haondt.Web.Services
{
    public class ComponentFactory(IHttpContextAccessor httpContext, IEnumerable<IComponentMiddleware> middlewares) : IComponentFactory
    {
        private readonly IComponentMiddleware[] _middlewares = middlewares.ToArray();
        private readonly IComponentMiddleware[] _middlewaresReversed = middlewares.Reverse().ToArray();

        public Task<IResult> RenderComponentAsync<T>(IRequestData? requestData = null, IResponseData? responseData = null) where T : IComponent, new()
        {
            return RenderComponentAsync<T>(new T(), requestData, responseData);
        }

        public Task<IResult> RenderComponentAsync<T>(T component, IRequestData? requestData = null, IResponseData? responseData = null) where T : IComponent
        {
            return RenderComponentAsync(component, typeof(T), requestData, responseData);
        }

        public Task<IResult> RenderComponentAsync(IComponent component, IRequestData? requestData = null, IResponseData? responseData = null)
        {
            return RenderComponentAsync(component, component.GetType(), requestData, responseData);
        }

        public virtual Task<IResult> RenderComponentAsync(IComponent component, Type componentType, IRequestData? requestData = null, IResponseData? responseData = null)
        {
            var request = requestData ?? httpContext.HttpContext?.Request.AsRequestData() ?? throw new ArgumentNullException(nameof(requestData));
            var response = responseData ?? httpContext.HttpContext?.Response.AsResponseData() ?? throw new ArgumentNullException(nameof(responseData));

            var renderDocumentAttribute = componentType.GetCustomAttributes(typeof(RenderDocumentAttribute), false).FirstOrDefault().AsOptional().Map(a => (RenderDocumentAttribute)a);
            var context = new RenderContext
            {
                Request = request,
                Response = response,
                RenderDocumentAttribute = renderDocumentAttribute,
                ShouldEmbedComponentIntoDocument = renderDocumentAttribute.HasValue,
                EmbedComponentIntoDocument = c => new Document { Content = c, Title = renderDocumentAttribute.Bind(a => a.Title.AsOptional()) }
            };
            foreach (var middleware in _middlewares)
                middleware.OnCreateContext(context);

            foreach (var middleware in _middlewaresReversed)
                (component, componentType) = middleware.OnRenderComponent(context, component, componentType);

            if (context.ShouldEmbedComponentIntoDocument)
            {
                component = context.EmbedComponentIntoDocument(component);
                componentType = component.GetType();
            }

            var rootComponent = new RootComponent
            {
                Component = component,
                Request = request,
                Response = response,
                Type = componentType,
            };

            return Task.FromResult<IResult>(new RazorComponentResult<RootComponent>(rootComponent.ToDictionary()));
        }
    }
}
