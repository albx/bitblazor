using System.Text.Json;
using System.Text.Json.Nodes;
using BitBlazor.Components;
using Bunit;

namespace BitBlazor.Test.Components.Tooltip;

public class BitTooltipTest
{
    private const string ModulePath = "./_content/BitBlazor/Components/Tooltip/BitTooltip.razor.js";

    private static JsonNode CaptureOptions(Action<ComponentParameterCollectionBuilder<BitTooltip>> configure)
    {
        using var ctx = new BunitContext();
        var module = ctx.JSInterop.SetupModule(ModulePath);
        var handle = module.SetupModule("BitTooltip.create", _ => true);
        handle.SetupVoid("dispose").SetVoidResult();

        ctx.Render<BitTooltip>(parameters =>
        {
            parameters.Add(p => p.Text, "Text");
            configure(parameters);
        });

        var invocation = module.Invocations["BitTooltip.create"].Single();
        return JsonSerializer.SerializeToNode(invocation.Arguments[2])!;
    }

    [Fact]
    public async Task BitTooltip_Should_Dispose_Instance_Handle_When_Disposed()
    {
        await using var ctx = new BunitContext();
        var module = ctx.JSInterop.SetupModule(ModulePath);
        var handle = module.SetupModule("BitTooltip.create", _ => true);
        handle.SetupVoid("dispose").SetVoidResult();

        ctx.Render<BitTooltip>(p => p.Add(c => c.Text, "Text"));
        Assert.Empty(handle.Invocations["dispose"]);

        await ctx.DisposeComponentsAsync();

        Assert.Single(handle.Invocations["dispose"]);
    }

    [Fact]
    public void BitTooltip_Should_Recreate_Instance_When_Parameters_Change()
    {
        using var ctx = new BunitContext();
        var module = ctx.JSInterop.SetupModule(ModulePath);
        var handle = module.SetupModule("BitTooltip.create", _ => true);
        handle.SetupVoid("dispose").SetVoidResult();

        var component = ctx.Render<BitTooltip>(p => p
            .Add(c => c.Text, "Initial text")
            .Add(c => c.Placement, TooltipPlacement.Top)
            .Add(c => c.FallbackPlacements, [TooltipPlacement.Left, TooltipPlacement.Right]));

        component.Render(p => p
            .Add(c => c.Text, "Initial text")
            .Add(c => c.Placement, TooltipPlacement.Top)
            .Add(c => c.FallbackPlacements, [TooltipPlacement.Left, TooltipPlacement.Right]));

        Assert.Single(module.Invocations["BitTooltip.create"]);

        component.Render(p => p
            .Add(c => c.Text, "Updated text")
            .Add(c => c.Placement, TooltipPlacement.Bottom)
            .Add(c => c.FallbackPlacements, [TooltipPlacement.Right, TooltipPlacement.Left]));

        var invocations = module.Invocations["BitTooltip.create"];
        Assert.Equal(2, invocations.Count);
        Assert.Equal("Updated text", invocations[1].Arguments[1]);

        var options = JsonSerializer.SerializeToNode(invocations[1].Arguments[2])!;
        Assert.Equal("bottom", (string?)options["placement"]);
        Assert.Equal(["right", "left"], options["fallbackPlacements"]!.AsArray().Select(n => (string?)n));

        component.Render(p => p.Add(c => c.Trigger, TooltipTrigger.Click));
        component.Render(p => p.Add(c => c.Trigger, TooltipTrigger.Click));

        invocations = module.Invocations["BitTooltip.create"];
        Assert.Equal(3, invocations.Count);
        Assert.Equal("click", (string?)JsonSerializer.SerializeToNode(invocations[2].Arguments[2])!["trigger"]);
    }

    [Fact]
    public void BitTooltip_Should_Send_Default_Options_To_Interop()
    {
        var options = CaptureOptions(_ => { });

        Assert.Equal("top", (string?)options["placement"]);
        Assert.Equal("hover focus", (string?)options["trigger"]);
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
    public void BitTooltip_Should_Map_Parameters_To_Interop_Options()
    {
        var options = CaptureOptions(p => p
            .Add(c => c.Placement, TooltipPlacement.Bottom)
            .Add(c => c.Trigger, TooltipTrigger.Click)
            .Add(c => c.HtmlEnabled, true)
            .Add(c => c.Animation, false)
            .Add(c => c.Sanitize, false)
            .Add(c => c.DelayShow, 200)
            .Add(c => c.DelayHide, 100)
            .Add(c => c.OffsetSkidding, 5)
            .Add(c => c.OffsetDistance, 10)
            .Add(c => c.FallbackPlacements, [TooltipPlacement.Left, TooltipPlacement.Auto])
            .Add(c => c.CssClass, "my-tooltip"));

        Assert.Equal("bottom", (string?)options["placement"]);
        Assert.Equal("click", (string?)options["trigger"]);
        Assert.True((bool)options["html"]!);
        Assert.False((bool)options["animation"]!);
        Assert.False((bool)options["sanitize"]!);
        Assert.Equal(200, (int)options["delay"]!["show"]!);
        Assert.Equal(100, (int)options["delay"]!["hide"]!);
        Assert.Equal("5,10", (string?)options["offset"]);
        Assert.Equal(["left", "auto"], options["fallbackPlacements"]!.AsArray().Select(n => (string?)n));
        Assert.Equal("my-tooltip", (string?)options["customClass"]);
    }

    [Theory]
    [InlineData(TooltipTrigger.Hover, "hover")]
    [InlineData(TooltipTrigger.Focus, "focus")]
    [InlineData(TooltipTrigger.Click, "click")]
    [InlineData(TooltipTrigger.Hover | TooltipTrigger.Focus, "hover focus")]
    [InlineData(TooltipTrigger.Hover | TooltipTrigger.Click, "hover click")]
    [InlineData(TooltipTrigger.Focus | TooltipTrigger.Click, "focus click")]
    [InlineData(TooltipTrigger.Hover | TooltipTrigger.Focus | TooltipTrigger.Click, "hover focus click")]
    // 8 was the removed Manual member: it must no longer override the other flags.
    [InlineData((TooltipTrigger)8, "")]
    [InlineData((TooltipTrigger)8 | TooltipTrigger.Focus, "focus")]
    public void BitTooltip_Should_Map_Trigger_Flags_To_Interop_Option(TooltipTrigger trigger, string expected)
    {
        var options = CaptureOptions(p => p.Add(c => c.Trigger, trigger));

        Assert.Equal(expected, (string?)options["trigger"]);
    }
}
