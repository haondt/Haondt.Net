
using Haondt.Core.Models;

namespace Haondt.Web.Kallisto.Services
{
    public record KallistoIconOptions
    {
        public Optional<string> Base { get; set; }
        public Optional<Dictionary<string, string>> NamedBases { get; set; }
    }
}
