# Testing with bUnit

Component tests live under `tests/BitBlazor.Test/`, organized by component or
form area. Existing tests may split markup-based rendering tests (`.razor`)
from behavior tests (`.cs`), for example
`Form/Checkbox/BitCheckboxTest.Rendering.razor` and
`Form/Checkbox/BitCheckboxTest.Behaviors.cs`.

The following follows the existing checkbox behavior test:

```csharp
using BitBlazor.Form;
using Bunit;

public class CheckboxExample
{
    [Fact]
    public void Checkbox_Changes_Bound_Value()
    {
        bool value = false;
        using var ctx = new BunitContext();

        var component = ctx.Render<BitCheckbox>(parameters => parameters
            .Add(p => p.Label, "Accept terms")
            .Add(p => p.Id, "accept-terms")
            .Bind(p => p.Value, value, v => value = v));

        component.Find("#accept-terms").Change(true);

        Assert.True(value);
    }
}
```

## Coverage

- Use `BunitContext` and the project's xUnit conventions. Test meaningful
  rendering, parameter combinations, event callbacks, custom classes, and
  attribute forwarding relevant to the change.
- For forms, establish an actual invalid state using the relevant `EditContext`
  and validation messages before asserting feedback. Calling
  `NotifyValidationStateChanged()` alone does not create an error.
- Assert accessible names, states, and relationships for the behavior actually
  being implemented. Do not assume the form base provides `IsInvalid` or that
  existing components automatically link validation messages.
- bUnit can verify rendered markup and callbacks but cannot establish full
  keyboard, visual, or assistive-technology behavior in a real browser. Add
  suitable browser/manual verification and report its limitations.
- Run the smallest relevant test selection, broadening when warranted. The
  test project targets .NET 10; the library targets .NET 9.
