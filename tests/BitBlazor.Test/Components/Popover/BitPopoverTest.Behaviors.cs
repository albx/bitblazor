using System.Text.Json;
using System.Text.Json.Nodes;
using BitBlazor.Components;
using Bunit;

namespace BitBlazor.Test.Components.Popover;

public class BitPopoverTest
{
    private const string ModulePath = "./_content/BitBlazor/Components/Popover/BitPopover.razor.js";

    private static JsonNode CaptureOptions(Action<ComponentParameterCollectionBuilder<BitPopover>> configure)
    {
        using var ctx = new BunitContext();
        var module = ctx.JSInterop.SetupModule(ModulePath);
        var handle = module.SetupModule("BitPopover.create", _ => true);
        handle.SetupVoid("dispose").SetVoidResult();

        ctx.Render<BitPopover>(parameters =>
        {
            parameters.Add(p => p.Content, "Content");
            configure(parameters);
        });

        var invocation = module.Invocations["BitPopover.create"].Single();
        return JsonSerializer.SerializeToNode(invocation.Arguments[3])!;
    }

    [Fact]
    public async Task BitPopover_Should_Dispose_Instance_Handle_When_Disposed()
    {
        await using var ctx = new BunitContext();
        var module = ctx.JSInterop.SetupModule(ModulePath);
        var handle = module.SetupModule("BitPopover.create", _ => true);
        handle.SetupVoid("dispose").SetVoidResult();

        ctx.Render<BitPopover>(p => p.Add(c => c.Content, "Content"));
        Assert.Empty(handle.Invocations["dispose"]);

        await ctx.DisposeComponentsAsync();

        Assert.Single(handle.Invocations["dispose"]);
    }

    [Fact]
    public void BitPopover_Should_Recreate_Instance_When_Parameters_Change()
    {
        using var ctx = new BunitContext();
        var module = ctx.JSInterop.SetupModule(ModulePath);
        var handle = module.SetupModule("BitPopover.create", _ => true);
        handle.SetupVoid("dispose").SetVoidResult();

        var component = ctx.Render<BitPopover>(p => p
            .Add(c => c.Title, "Initial title")
            .Add(c => c.Content, "Initial content")
            .Add(c => c.Placement, PopoverPlacement.Top)
            .Add(c => c.FallbackPlacements, [PopoverPlacement.Left, PopoverPlacement.Right]));

        component.Render(p => p
            .Add(c => c.Title, "Initial title")
            .Add(c => c.Content, "Initial content")
            .Add(c => c.Placement, PopoverPlacement.Top)
            .Add(c => c.FallbackPlacements, [PopoverPlacement.Left, PopoverPlacement.Right]));

        Assert.Single(module.Invocations["BitPopover.create"]);

        component.Render(p => p
            .Add(c => c.Title, "Updated title")
            .Add(c => c.Content, "Updated content")
            .Add(c => c.Placement, PopoverPlacement.Bottom)
            .Add(c => c.FallbackPlacements, [PopoverPlacement.Right, PopoverPlacement.Left]));

        var invocations = module.Invocations["BitPopover.create"];
        Assert.Equal(2, invocations.Count);
        Assert.Equal("Updated title", invocations[1].Arguments[1]);
        Assert.Equal("Updated content", invocations[1].Arguments[2]);

        var options = JsonSerializer.SerializeToNode(invocations[1].Arguments[3])!;
        Assert.Equal("bottom", (string?)options["placement"]);
        Assert.Equal(["right", "left"], options["fallbackPlacements"]!.AsArray().Select(n => (string?)n));

        component.Render(p => p.Add(c => c.Trigger, PopoverTrigger.Focus));
        component.Render(p => p.Add(c => c.Trigger, PopoverTrigger.Focus));

        invocations = module.Invocations["BitPopover.create"];
        Assert.Equal(3, invocations.Count);
        Assert.Equal("focus", (string?)JsonSerializer.SerializeToNode(invocations[2].Arguments[3])!["trigger"]);
    }

    [Fact]
    public void BitPopover_Should_Send_Default_Options_To_Interop()
    {
        var options = CaptureOptions(_ => { });

        Assert.Equal("top", (string?)options["placement"]);
        Assert.Equal("click", (string?)options["trigger"]);
        Assert.True((bool)options["animation"]!);
        Assert.True((bool)options["sanitize"]!);
        Assert.False((bool)options["html"]!);
        Assert.Equal("0,0", (string?)options["offset"]);
        Assert.Equal(0, (int)options["delay"]!["show"]!);
        Assert.Equal(0, (int)options["delay"]!["hide"]!);
        Assert.Equal(["top", "right", "bottom", "left"], options["fallbackPlacements"]!.AsArray().Select(n => (string?)n));
        Assert.Null(options["customClass"]);
    }

    [Fact]
    public void BitPopover_Should_Map_Parameters_To_Interop_Options()
    {
        var options = CaptureOptions(p => p
            .Add(c => c.Placement, PopoverPlacement.Bottom)
            .Add(c => c.Trigger, PopoverTrigger.Hover)
            .Add(c => c.HtmlEnabled, true)
            .Add(c => c.Animation, false)
            .Add(c => c.Sanitize, false)
            .Add(c => c.DelayShow, 200)
            .Add(c => c.DelayHide, 100)
            .Add(c => c.OffsetSkidding, 5)
            .Add(c => c.OffsetDistance, 10)
            .Add(c => c.FallbackPlacements, [PopoverPlacement.Left, PopoverPlacement.Auto])
            .Add(c => c.CssClass, "my-popover"));

        Assert.Equal("bottom", (string?)options["placement"]);
        Assert.Equal("hover", (string?)options["trigger"]);
        Assert.True((bool)options["html"]!);
        Assert.False((bool)options["animation"]!);
        Assert.False((bool)options["sanitize"]!);
        Assert.Equal(200, (int)options["delay"]!["show"]!);
        Assert.Equal(100, (int)options["delay"]!["hide"]!);
        Assert.Equal("5,10", (string?)options["offset"]);
        Assert.Equal(["left", "auto"], options["fallbackPlacements"]!.AsArray().Select(n => (string?)n));
        Assert.Equal("my-popover", (string?)options["customClass"]);
    }

    [Theory]
    [InlineData(PopoverTrigger.Hover, "hover")]
    [InlineData(PopoverTrigger.Focus, "focus")]
    [InlineData(PopoverTrigger.Click, "click")]
    [InlineData(PopoverTrigger.Hover | PopoverTrigger.Focus, "hover focus")]
    [InlineData(PopoverTrigger.Hover | PopoverTrigger.Click, "hover click")]
    [InlineData(PopoverTrigger.Focus | PopoverTrigger.Click, "focus click")]
    [InlineData(PopoverTrigger.Hover | PopoverTrigger.Focus | PopoverTrigger.Click, "hover focus click")]
    // 8 was the removed Manual member: it must no longer override the other flags.
    [InlineData((PopoverTrigger)8, "")]
    [InlineData((PopoverTrigger)8 | PopoverTrigger.Focus, "focus")]
    public void BitPopover_Should_Map_Trigger_Flags_To_Interop_Option(PopoverTrigger trigger, string expected)
    {
        var options = CaptureOptions(p => p.Add(c => c.Trigger, trigger));

        Assert.Equal(expected, (string?)options["trigger"]);
    }
}
