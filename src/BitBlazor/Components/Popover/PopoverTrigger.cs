namespace BitBlazor.Components;

/// <summary>
/// Defines how a <see cref="BitPopover"/> is triggered. Values can be combined
/// (for example <c>Hover | Focus</c>).
/// </summary>
[Flags]
public enum PopoverTrigger
{
    /// <summary>The popover is shown when the trigger element is clicked.</summary>
    Click = 1,

    /// <summary>The popover is shown when the pointer hovers over the trigger element.</summary>
    Hover = 2,

    /// <summary>The popover is shown when the trigger element receives focus.</summary>
    Focus = 4
}
