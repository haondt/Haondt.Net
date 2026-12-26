using Haondt.Web.Kallisto.Attributes;
using Haondt.Web.Core.Models;
using Microsoft.AspNetCore.Components;
using Haondt.Core.Models;

namespace Haondt.Web.Kallisto.Components
{
    public enum FrameTemplate
    {
        Panel,
        Card,
        ButtonContainer,
        ChipContainer,
    }

    public enum FrameFlex
    {
        Column,
        Row,
        ColumnWrap,
        RowWrap,
        Responsive,
    }

    public enum FrameGrid
    {
        Two,
        TwoCollapsible,
        FillTwo,
        FillTwoCollapsible,
        Three,
        ThreeCollapsible,
        FillThree,
        FillThreeCollapsible,
        Four,
        FourCollapsible,
        FillFour,
        FillFourCollapsible,
    }

    public enum FrameJustify
    {
        Start,
        End,
        Center,
        SpaceBetween,
        SpaceAround,
    }

    public enum FrameAlign
    {
        Start,
        End,
        Center,
        Stretch,
    }

    public enum FrameGap
    {
        None,
        Line,
        Control,
        Card,
        Panel,
        Article,
        S,
        M,
        L,
        Xl,
        Twoxl,
    }

    public enum FramePadding
    {
        None,
        Line,
        Control,
        Card,
        Panel,
        Article,
        S,
        M,
        L,
        Xl,
        Twoxl,
    }

    public enum FrameSpacing
    {
        None,
        Line,
        Control,
        Card,
        Panel,
        Article,
        S,
        M,
        L,
        Xl,
        Twoxl,
    }

    public enum FrameBorder
    {
        None,
        Control,
        Card,
        Panel,
    }

    public enum FrameRadius
    {
        None,
        Default,
        Card,
        Panel,
    }

    /// <summary>
    /// A general-purpose layout container.
    /// </summary>
    public class KFrame : KallistoComponent
    {
        public const string TAG = "k-frame";
        protected override string TagName => TAG;

        /// <summary>
        /// A set of defaults for other attributes, which can be selectively overridden
        /// </summary>
        [Parameter, RootAttribute] public FrameTemplate? Template { get; set; }
        /// <summary>
        /// Lays the content out as a flex container
        /// </summary>
        [Parameter, RootAttribute] public FrameFlex? Flex { get; set; }
        /// <summary>
        /// Lays the content out as a grid
        /// </summary>
        [Parameter, RootAttribute] public FrameGrid? Grid { get; set; }
        /// <summary>
        /// How the children are distributed along the main axis
        /// </summary>
        [Parameter, RootAttribute] public FrameJustify? Justify { get; set; }
        /// <summary>
        /// How the children are aligned on the cross axis
        /// </summary>
        [Parameter, RootAttribute] public FrameAlign? Align { get; set; }
        /// <summary>
        /// The spacing between the children
        /// </summary>
        [Parameter, RootAttribute] public FrameGap? Gap { get; set; }
        /// <summary>
        /// The spacing between the border and the children
        /// </summary>
        [Parameter, RootAttribute] public FramePadding? Padding { get; set; }
        /// <summary>
        /// Sets both gap and padding
        /// </summary>
        [Parameter, RootAttribute] public FrameSpacing? Spacing { get; set; }
        /// <summary>
        /// Styling templates for the frame's border
        /// </summary>
        [Parameter, RootAttribute] public FrameBorder? Border { get; set; }
        /// <summary>
        /// The border radius
        /// </summary>
        [Parameter, RootAttribute] public FrameRadius? Radius { get; set; }
        /// <summary>
        /// Adds styling to indicate the frame is clickable
        /// </summary>
        [Parameter, RootAttribute] public bool Clickable { get; set; }
    }
}
