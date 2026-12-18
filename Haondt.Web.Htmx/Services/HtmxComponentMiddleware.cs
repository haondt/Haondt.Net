using Haondt.Web.Htmx.Components;
using Haondt.Web.Htmx.Extensions;
using Haondt.Web.Services;

namespace Haondt.Web.Htmx.Services
{
    public class HtmxComponentMiddleware : ComponentMiddleware
    {
        public override void OnCreateContext(RenderContext context)
        {
            if (context.Request.IsHxRequest())
                context.ShouldEmbedComponentIntoDocument = false;
            context.EmbedComponentIntoDocument = c => new HtmxDocument { Content = c };
        }
    }
}
