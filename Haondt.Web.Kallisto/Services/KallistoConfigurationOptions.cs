
using Haondt.Core.Models;

namespace Haondt.Web.Kallisto.Services
{
    public record KallistoConfigurationOptions
    {
        public Optional<KallistoIconOptions> Icon { get; set; }
        public Optional<KallistoProgressiveLoadingOptions> Progressive { get; set; }
    }
}
