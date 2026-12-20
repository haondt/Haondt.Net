using Haondt.Core.Models;

namespace Haondt.Web.Kallisto.Services
{
    public enum UnreadyStyle
    {
        ContentVisibility,
        Visibility
    }

    public enum During
    {
        Always,
        Load
    }

    public enum Order
    {
        Document,
        Breadth
    }

    public record KallistoProgressiveLoadingOptions
    {
        public Optional<string> MinBlockLimit { get; set; }
        public Optional<string> MaxBlockLimit { get; set; }
        public Optional<UnreadyStyle> UnreadyStyle { get; set; }
        public Optional<During> During { get; set; }
        public Optional<Order> Order { get; set; }
    }
}
