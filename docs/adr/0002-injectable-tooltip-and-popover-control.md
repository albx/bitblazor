# ADR 0002 — Injectable control of tooltips and popovers

- **Status**: Accepted; implementation pending
- **Date**: 2026-12-23
- **Scope**: `BitTooltip`, `BitPopover`, their JavaScript handles and service registration
- **Related**: [#110](https://github.com/albx/bitblazor/issues/110), [ADR 0001](0001-collocated-js-modules-for-tooltip-and-popover.md)

## Context and problem space

`TooltipTrigger.Manual` and `PopoverTrigger.Manual` disable automatic activation
and are documented as programmatically controlled. However, neither component
offers a Blazor control API. Each component's collocated JavaScript creates a
Bootstrap instance and returns a handle exposing only `dispose`.

The components render a wrapper and attach the Bootstrap instance to its first
child element. They own the JS instance and recreate it when relevant options or
content change. The existing interop semaphore serializes initialization,
recreation and disposal.

The solution must allow a page to control an instance from inline markup, as
well as from components elsewhere in the same service scope, without requiring a
component reference or modifications to the wrapped child.

## Options considered

1. **Public methods on the component via `@ref`**: simple and local, but requires
   consumers to keep component references and does not provide direct lookup
   from unrelated components.
2. **A cascaded controller**: useful to descendants, but cascading values do not
   flow up to the page that renders the popover. Inline markup and third-party
   children cannot directly consume the controller.
3. **A controller passed as a parameter**: supports inline markup without
   `@ref`, but requires each owner to create and pass a controller. Sharing it
   with unrelated components remains the application's responsibility.
4. **Scoped injectable services**: allow callers to address registered components
   by ID from the same scope. This adds registration and lifecycle complexity,
   but meets the desired usage without a component reference.

## Decision

Choose **option 4**. Provide `IPopoverService` and `ITooltipService`, registered
through a single extensible `AddBitBlazor()` service-collection extension.

### Public API and startup

Both interfaces provide the same API:

```csharp
public interface IPopoverService
{
    Task<bool> ShowAsync(string id);
    Task<bool> HideAsync(string id);
    Task<bool> ToggleAsync(string id);
}
```

`ITooltipService` provides the equivalent methods. Place each interface and its
implementation in its related component directory:
`src\BitBlazor\Components\Popover` or `src\BitBlazor\Components\Tooltip`.
Document all public APIs. Each service is scoped; it must not be a singleton or
share registrations across service scopes. The resolved public service and its
component-facing registry must be the same scoped instance.

Place the extension in `src\BitBlazor\DependencyInjection`, using the
`BitBlazor.DependencyInjection` namespace. `AddBitBlazor()` returns
`IServiceCollection`, validates its argument, and uses idempotent registrations
such as `TryAddScoped`.

Consumers **must call `AddBitBlazor()`** wherever either component is used.
Server and WebAssembly hosts each need registration when both execute the
components, including Auto/prerendered applications. Missing registration
should fail through normal Blazor DI resolution.

Illustrative usage after implementation:

```razor
@inject IPopoverService Popovers

<BitPopover Id="details" Trigger="PopoverTrigger.Manual" Content="Details">
    <button type="button" @onclick="ToggleDetailsAsync">Toggle details</button>
</BitPopover>

@code {
    private async Task ToggleDetailsAsync()
    {
        bool dispatched = await Popovers.ToggleAsync("details");
        // The application can handle an unavailable target when dispatched is false.
    }
}
```

### Identity and registration

- The key is the component's effective **wrapper** ID, not the trigger child's
  ID and not Bootstrap's generated popup ID. An explicit `Id` remains on the
  wrapper, consistent with `BitComponentBase`.
- Without a non-whitespace `Id`, generate one private fallback ID per component
  instance, render it on the wrapper, and register it. Do not overwrite the
  consumer's `Id` parameter. Consumers who need a predictable service key
  should supply an explicit ID.
- Keys use ordinal, case-sensitive comparison. Duplicate IDs in the same
  component service scope cause a descriptive registration exception; the
  existing registration is never replaced. Independently of service registries,
  HTML IDs must be unique across the whole document, including across types.
- If an explicit ID changes, validate/register the new key before releasing the
  old one; returning to an absent ID reuses the stable fallback. Registration
  ownership tokens or equivalent checks prevent stale cleanup from unregistering
  another component.
- Register during the component lifecycle, but registration does not imply JS
  readiness. Unregister promptly on disposal, even if JS cleanup subsequently
  fails. Keep registry operations atomic and never hold a registry lock across
  an await or while invoking component callbacks.

### Command and lifecycle semantics

- `true` means the ready component successfully dispatched the command to its
  current Bootstrap instance. It does **not** mean a visual transition finished
  or that visibility changed; Bootstrap may ignore or prevent a command.
- Return `false` for an unknown target, pending or unavailable initialization,
  missing child/JS instance, disposal, or expected interop disconnection or
  shutdown. Do not queue or automatically retry commands.
- Reject null or whitespace IDs with argument validation exceptions; propagate
  unexpected interop failures.
- Commands are supported in any trigger mode. Manual mode remains the principal
  use case, and its flag retains precedence over other trigger flags.
- Store component callbacks rather than JS handles or DOM lookups. The component
  dispatches callbacks through its renderer using `InvokeAsync`, then serializes
  interop with the existing semaphore. Recheck registration, disposal and
  readiness after serialization so a command cannot use a stale handle. Do not
  hold the semaphore while waiting to enter the renderer.
- Continue to recreate the JS instance when relevant settings change; commands
  must use the current handle. Preserve disposal during pending initialization.
- Static SSR renders markup but has no interactive JS instance; commands cannot
  dispatch and return `false`. Prerendering and interactive execution can have
  separate scopes and must not rely on shared registrations.

### JavaScript and accessibility

Extend each existing collocated handle with `show`, `hide`, and `toggle` methods
that forward to its Bootstrap instance. Keep the existing disposal path and
its mutation-observer, event-listener and attribute-restoration behavior.
Public `hide` must not call `hideIfVisible()`, which disables the instance and is
designed for disposal.

Manual mode must be usable from keyboard-operable controls. Examples must include
an explicit hide action or keyboard dismissal handler; manual mode itself must
not be described as providing automatic dismissal. Keep popup content
non-interactive and preserve existing ARIA behavior.

## Consequences

### Benefits

- Inline markup and unrelated components in the same scope can control a popup
  without `@ref` or a custom child component.
- The owning component retains lifecycle and interop control; service lookup
  does not depend on DOM queries or a particular JS handle.
- One startup extension can register future BitBlazor services.

### Costs and compatibility

- Requiring `AddBitBlazor()` is a **breaking startup change**, including for
  consumers using only automatic triggers. Update migration guidance and all
  affected application hosts.
- Previously anonymous wrappers gain generated IDs, changing rendered markup.
- The service introduces scoped registries, duplicate-ID handling, renderer
  dispatch, and disposal/concurrency responsibilities.
- A `true` result is a dispatch acknowledgement, not visibility state.
- The service does not provide cross-circuit access or a global registry.

## Implementation guide

1. Add the public service interfaces and internal implementations beside their
   respective components. Add idempotent scoped `AddBitBlazor()` registration
   in `BitBlazor.DependencyInjection`.
2. Integrate effective IDs, registration, safe re-registration and cleanup into
   `src\BitBlazor\Components\Tooltip\BitTooltip.razor.cs` and
   `src\BitBlazor\Components\Popover\BitPopover.razor.cs`. Limit ID behavior
   changes to these components; do not change `BitComponentBase` globally.
3. Add command forwarding to the two collocated `.razor.js` handles, preserving
   their existing cleanup.
4. Register services in `stories\BitBlazor.Stories\Program.cs`, the sample
   server `samples\BitBlazor.Sample\BitBlazor.Sample\Program.cs`, and the sample
   client `samples\BitBlazor.Sample\BitBlazor.Sample.Client\Program.cs`.
5. Add manual-control stories with explicit IDs, keyboard-operable controls and
   show/hide/toggle actions. Update `README.md`, `docs\README.md`, the two
   component docs, `docs\enumerations.md`, enum XML comments and the changelog.
   Explain startup, IDs, scope, result semantics and the breaking changes.
6. Update existing bUnit contexts to register services and rendering assertions
   to allow generated IDs; add the regression coverage below.

### Regression and validation

- For both services, verify each command, correct selection among multiple
  components, and manual flag precedence.
- Cover scoped isolation, repeated service registration, explicit and stable
  generated IDs, ID changes, duplicate rejection, disposal and ID reuse.
- Cover unknown, pending, null-instance, disposed and disconnected targets;
  verify there is no queued invocation.
- Verify commands use the replacement handle after settings changes, and cover
  command races with initialization, recreation and disposal where feasible.
- Test parent-owned inline controls using the injected service, without `@ref`.
- Retain existing option, rendering, attribute-forwarding and cleanup tests.
- Run targeted Tooltip/Popover and service tests, build `BitBlazor.sln` in
  Release, and run the complete `tests\BitBlazor.Test\BitBlazor.Test.csproj`.
- bUnit mocks cannot prove browser behavior. Smoke-test the stories with actual
  Bootstrap JS for commands, keyboard controls, description cleanup and
  recreation; document any remaining browser verification limitation. Do not
  introduce a new JS test framework solely for this issue.

## Out of scope

Component-reference APIs, cascading or parameter-based controllers, queued
commands, two-way visibility binding, animation-completion events, cross-scope
control, dynamic popup creation, changing-child attachment, and a broader
accessibility or JavaScript-testing redesign.
