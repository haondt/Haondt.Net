
using Microsoft.AspNetCore.Components;

namespace Haondt.Web.Services
{
    public interface IComponentMiddleware
    {
        public void OnCreateContext(RenderContext context);
        public (IComponent component, Type ComponentType) OnRenderComponent(RenderContext context, IComponent component, Type componentType);
    }
}
