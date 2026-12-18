using Haondt.Web.BulmaCSS.Components;
using Haondt.Web.Services;
using Microsoft.AspNetCore.Components;

namespace Haondt.Web.BulmaCSS.Services
{
    public class BulmaCSSComponentMiddleware : ComponentMiddleware
    {
        public override (IComponent component, Type ComponentType) OnRenderComponent(RenderContext context, IComponent component, Type componentType)
        {
            if (context.ShouldEmbedComponentIntoDocument)
            {
                component = new Layout
                {
                    NavigationBar = new(),
                    Content = component
                };
                componentType = component.GetType();
            }

            return (component, componentType);
        }
    }
}
