using System.Security.Cryptography;
using Haondt.Web.Core.Extensions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Haondt.Web.Core.Services
{
    public class ComponentStringRenderer(HtmlRenderer htmlRenderer) : IComponentStringRenderer
    {
        public Task<string> RenderComponentAsync(IComponent component, Type componentType)
        {
            return htmlRenderer.Dispatcher.InvokeAsync(async () =>
            {
                var dictionary = component.ToDictionary();
                var parameterView = ParameterView.FromDictionary(dictionary);
                var output = await htmlRenderer.RenderComponentAsync(componentType, parameterView);
                // preemptively adding this for when we figure out how to compress the responses
                var noise = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
                return output.ToHtmlString() + $"<!-- noise__{noise} -->";
            });
        }

        public Task<string> RenderComponentAsync<T>() where T : IComponent, new() => RenderComponentAsync(new T());

        public Task<string> RenderComponentAsync<T>(T component) where T : IComponent => RenderComponentAsync(component, typeof(T));

        public Task<string> RenderComponentAsync(IComponent component) => RenderComponentAsync(component, component.GetType());
    }
}

