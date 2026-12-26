using Haondt.Web.Kallisto.Attributes;
using Haondt.Web.Core.Models;
using Microsoft.AspNetCore.Components;
using Haondt.Core.Models;

namespace Haondt.Web.Kallisto.Components
{
    public enum ButtonVariant
    {
        Fill,
        Ghost,
        Plain,
        Outline,
        Border,
        Borderless,
    }

    public enum ButtonColor
    {
        TextStrong,
        Text,
        TextWeak,
        Primary,
        Accent,
        Danger,
        Success,
        Secret,
    }

    public enum ButtonType
    {
        Button,
        Submit,
        Reset,
    }

    /// <summary>
    /// A component for the user to click on, often to trigger some kind of action.
    /// </summary>
    public class KButton : KallistoComponent
    {
        public const string TAG = "k-button";
        protected override string TagName => TAG;

        /// <summary>
        /// The visual style
        /// </summary>
        [Parameter, RootAttribute] public ButtonVariant? Variant { get; set; } = ButtonVariant.Fill;
        /// <summary>
        /// The color the look is drawn in
        /// </summary>
        [Parameter, RootAttribute] public ButtonColor? Color { get; set; } = ButtonColor.Text;
        /// <summary>
        /// What a click does to the form
        /// </summary>
        [Parameter, RootAttribute] public ButtonType? Type { get; set; } = ButtonType.Button;
        /// <summary>
        /// The form to submit or reset
        /// </summary>
        /// <remarks>Value: An element <c>id</c></remarks>
        [Parameter, RootAttribute] public string? Form { get; set; }
        /// <summary>
        /// The name the button submits its <c>[value]</c> under when it submits the form
        /// </summary>
        [Parameter, RootAttribute] public string? Name { get; set; }
        /// <summary>
        /// What the button submits under its <c>[name]</c>
        /// </summary>
        [Parameter, RootAttribute] public string? Value { get; set; }
        /// <summary>
        /// Submits without validating the form
        /// </summary>
        [Parameter, RootAttribute] public bool Formnovalidate { get; set; }
        /// <summary>
        /// Faded and not clickable
        /// </summary>
        [Parameter, RootAttribute] public bool Disabled { get; set; }
        /// <summary>
        /// Makes the button a switch that toggles <c>[toggled]</c> on click
        /// </summary>
        [Parameter, RootAttribute] public bool Toggleable { get; set; }
        /// <summary>
        /// Whether a <c>[toggleable]</c> button is on
        /// </summary>
        [Parameter, RootAttribute] public bool Toggled { get; set; }
        /// <summary>
        /// Shows a spinner in place of the label and blocks clicks
        /// </summary>
        [Parameter, RootAttribute] public bool Loading { get; set; }
        /// <summary>
        /// Events that turn <c>[loading]</c> on
        /// </summary>
        /// <remarks>Value: a list of event names</remarks>
        [Parameter, RootAttribute] public ClassContainer? Showloading { get; set; }
        /// <summary>
        /// Events that turn <c>[loading]</c> off
        /// </summary>
        /// <remarks>Value: a list of event names</remarks>
        [Parameter, RootAttribute] public ClassContainer? Hideloading { get; set; }
        /// <summary>
        /// Elements that dispatch the <c>[*loading]</c> events
        /// </summary>
        [Parameter, RootAttribute] public string? Loadingsource { get; set; }
        /// <summary>
        /// How long a <c>show</c> event waits before the spinner appears
        /// </summary>
        [Parameter, RootAttribute] public Duration? Loadingdelay { get; set; }
    }
}
