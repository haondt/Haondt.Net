using Haondt.Web.Core.Models;

namespace Haondt.Web.Kallisto.Models
{
    public static class KallistoStylesheets
    {
        public const string Kallisto = "kallisto.min.css";
        public const string Utils = "kallisto.utils.min.css";
        public const string Elements = "kallisto.elements.min.css";
        public const string Lite = "kallisto.lite.min.css";
        public const string LiteFrame = "kallisto.lite-frame.min.css";
        public const string Extras = "kallisto.extras.min.css";
        public static string Theme(KallistoTheme theme) => $"kallisto.{StringFormatter.PascalToKebabCase(theme.ToString())}.min.css";
    }
}

