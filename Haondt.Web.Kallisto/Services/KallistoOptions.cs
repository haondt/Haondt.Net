using Haondt.Core.Models;
using Haondt.Web.Kallisto.Models;

namespace Haondt.Web.Kallisto.Services
{
    public class KallistoOptions
    {
        public string KallistoScriptUriBase { get; set; } = "/static/haondt/Haondt.Web.Kallisto/vendored/@haondt/kallisto/dist/";
        public Optional<KallistoConfigurationOptions> Options { get; set; }
        public List<string> AdditionalStylesheets { get; set; } = [];
        public Optional<KallistoTheme> Theme { get; set; } = KallistoTheme.Ichor;
    }
}
