using Haondt.Core.Models;

namespace Haondt.Web.Kallisto.Services
{
    public class KallistoOptions
    {
        public string KallistoScriptUriBase { get; set; } = "/static/haondt/Haondt.Web.Kallisto/vendored/@haondt/kallisto/dist/";
        public Optional<KallistoConfigurationOptions> Options { get; set; }
    }
}
