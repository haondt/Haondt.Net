using Haondt.Net.Web.Htmx.Components;
using Haondt.Web.Components;
using Haondt.Web.Core.Attributes;
using Haondt.Web.Core.Extensions;
using Haondt.Web.Core.Http;
using Haondt.Web.Htmx.Extensions;
using Haondt.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Haondt.Web.Htmx.Services
{
    public class HtmxComponentFactory(IHttpContextAccessor httpContext) : ComponentFactory(httpContext)
    {
        protected override IComponent EmbedComponentIntoDocument(IComponent component)
        {
            return new HtmxDocument { Content = component };
        }

        public override async Task<IResult> RenderComponentAsync(IComponent component, Type componentType, IRequestData? requestData = null, IResponseData? responseData = null)
        {
            var request = requestData ?? _httpContext.HttpContext?.Request.AsRequestData() ?? throw new ArgumentNullException(nameof(requestData));
            var response = responseData ?? _httpContext.HttpContext?.Response.AsResponseData() ?? throw new ArgumentNullException(nameof(responseData));

            if (!request.IsHxRequest() && componentType.GetCustomAttributes(typeof(RenderPageAttribute), false).Length != 0)
            {
                component = EmbedComponentIntoDocument(component);
                componentType = component.GetType();
            }


            var rootComponent = new RootComponent
            {
                Component = component,
                Request = request,
                Response = response,
                Type = componentType,
            };

            return new RazorComponentResult<RootComponent>(rootComponent.ToDictionary());
        }
    }
}
