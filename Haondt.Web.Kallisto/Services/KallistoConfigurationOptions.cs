
using Haondt.Core.Models;
using Haondt.Web.Core.Models;
using Haondt.Web.Services;

namespace Haondt.Web.Kallisto.Services
{
    public record KallistoConfigurationOptions
    {
        public Optional<KallistoIconOptions> Icon { get; set; }
        public Optional<KallistoProgressiveLoadingOptions> Progressive { get; set; }

        public MetaDescriptor ToMetaDescriptor()
        {
            var attributes = new Dictionary<string, string>();
            if (Icon.TryGetValue(out var icon))
            {
                var attribute = new Dictionary<string, string>();
                if (icon.Base.TryGetValue(out var iconBase))
                    attribute[nameof(icon.Base).ToLowerInvariant()] = iconBase;
                if (icon.NamedBases.TryGetValue(out var namedBases))
                    foreach (var namedBase in namedBases)
                        attribute[$"{nameof(icon.NamedBases).ToLowerInvariant()}:{namedBase.Key}"] = namedBase.Value;
                attributes[$"data-k-{StringFormatter.PascalToKebabCase(nameof(Icon))}"] = string.Join(' ', attribute.Select(kvp => $"{kvp.Key}={kvp.Value}"));
            }
            if (Progressive.TryGetValue(out var progressive))
            {
                var attribute = new Dictionary<string, string>();
                if (progressive.MinBlockLimit.TryGetValue(out var minBlockLimit))
                    attribute[nameof(progressive.MinBlockLimit).ToLowerInvariant()] = minBlockLimit;
                if (progressive.MaxBlockLimit.TryGetValue(out var maxBlockLimit))
                    attribute[nameof(progressive.MaxBlockLimit).ToLowerInvariant()] = maxBlockLimit;
                if (progressive.UnreadyStyle.TryGetValue(out var unreadyStyle))
                    attribute[nameof(progressive.UnreadyStyle).ToLowerInvariant()] = StringFormatter.PascalToKebabCase(unreadyStyle.ToString());
                if (progressive.During.TryGetValue(out var during))
                    attribute[nameof(progressive.During).ToLowerInvariant()] = StringFormatter.PascalToKebabCase(during.ToString());
                if (progressive.Order.TryGetValue(out var order))
                    attribute[nameof(progressive.Order).ToLowerInvariant()] = StringFormatter.PascalToKebabCase(order.ToString());
                attributes[$"data-k-{StringFormatter.PascalToKebabCase(nameof(Progressive))}"] = string.Join(' ', attribute.Select(kvp => $"{kvp.Key}={kvp.Value}"));
            }

            return new MetaDescriptor
            {
                Name = "kallisto-config",
                AdditionalAttributes = attributes
            };
        }
    }
}
