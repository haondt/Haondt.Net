using Haondt.Core.Models;

namespace Haondt.Web.Htmx.Services
{
    public class HtmxOptions
    {
        public HashSet<string> Extensions { get; set; } = [];
        public Optional<string> HtmxScriptUri { get; set; } = "/static/haondt/Haondt.Web.Htmx/vendored/htmx.org/dist/htmx.min.js";
        public Optional<string> HyperscriptScriptUri { get; set; } = "/static/haondt/Haondt.Web.Htmx/vendored/hyperscript.org/dist/_hyperscript.min.js";
    }
}
