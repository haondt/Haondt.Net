
using Haondt.Web.Kallisto.Attributes;
using Microsoft.AspNetCore.Components;

namespace Haondt.Web.Kallisto.Components
{
    public enum ButtonVariant
    {
        Fill,
        Ghost,
        Plain,
        Outline,
        Border,
        Borderless
    }

    public enum ButtonColor
    {
        Text,
        TextStrong,
        TextWeak,
        Primary,
        Accent,
        Danger,
        Success,
        Secret
    }

    public enum ButtonType
    {
        Button,
        Submit,
        Reset
    }

    public class KButton : KallistoComponent
    {
        [Parameter, RootAttribute] public ButtonVariant? Variant { get; set; }
        [Parameter, RootAttribute] public ButtonColor? Color { get; set; }
        [Parameter, RootAttribute] public ButtonType? Type { get; set; }
    }
}
