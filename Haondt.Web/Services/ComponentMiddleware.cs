
using Microsoft.AspNetCore.Components;

namespace Haondt.Web.Services
{
    public abstract class ComponentMiddleware : IComponentMiddleware
    {
        public virtual void OnCreateContext(RenderContext context) { }

        public virtual (IComponent component, Type ComponentType) OnRenderComponent(RenderContext context, IComponent component, Type componentType) => (component, componentType);
    }
}
