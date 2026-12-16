# Tween example

Open `TweenExample.unity` and enter Play Mode. The example uses authored UI Toolkit visuals, while the animation logic
uses only the public Tween API; the scene intentionally uses the lazy default manager with no composition root.

## Composition (code-only)

`TweenCompositionExample.cs` is a code-only composition example (no scene) for projects that own the manager lifetime
through a DI container such as RD.DependencyInjection. The scope registers an independent `TweenManager` singleton and a service that consumes it:

```csharp
protected override void Configure(IContainerBuilder builder)
{
    builder.Register<TweenManager>(Lifetime.Singleton);

    builder.Register<HudPulseService>(Lifetime.Singleton);
}
```

`HudPulseService` receives the manager through constructor injection and creates tweens with `tweens.To(...)`, so its
animations live and die with that manager, not with the global default. The module itself has no DI dependency; the
manager is disposed with its owner and kills its active tweens.

## What to try

1. **Launch Sequence** creates unplayed property tweens and passes them to `Append` and `Join`. The sequence takes
   ownership, and a final interval delays completion.
2. **Compare Linear / Back / Bounce** runs three children on one sequence timeline so their easing differences are
   directly visible.
3. **Start Infinite Yoyo** configures `SetLoops(-1, TweenLoopType.Yoyo)`. Use Pause, Resume, Rewind, Complete, and Kill
   to inspect lifecycle behavior.
4. **Play Unscaled Hit Feedback** uses unscaled time and a separate ID, so it is independent from the main animation.
5. **Launch and Await Completion** awaits `WaitForCompletionAsync` with a token tied to the bound view. Killing the tween also
   releases the waiter. Detaching the view or disabling the controller cancels it.

The live state shows the current lifecycle state, normalized position, completed loops, active standalone tween count,
and ID lookup.

## Common property tween

`Tween.To` works with any property that can be read and written using one of the supported value types:

```csharp
TweenCore tween = Tween.To(
        owner,
        () => healthBarAlpha,
        value => healthBarAlpha = value,
        1f,
        0.25f)
    .From(0f)
    .SetEase(EaseType.OutQuad)
    .SetId("health-bar-show");
```

The tween captures its start value when playback actually reaches it, not when it is constructed. `From` supplies and
immediately applies an explicit start value at preparation time. `SetRelative` treats the configured end value as an
offset.

## Sequence ownership

Create children with `autoPlay: false`. Once appended, a child belongs to that sequence and must not be played, paused,
killed, or awaited directly. Control and await the sequence instead.

```csharp
var move = Tween.To(owner, GetPosition, SetPosition, target, 0.4f, autoPlay: false);
var color = Tween.To(owner, GetColor, SetColor, highlight, 0.2f, autoPlay: false);

TweenSequence sequence = Tween.Sequence()
    .Append(move)
    .Join(color)
    .AppendInterval(0.1f);

sequence.SetTarget(owner).Play();
```

An already playing child is rejected and continues playing independently.

Child callbacks are intentionally rejected because callbacks during seeking, rewind, and sequence evaluation are
ambiguous. Attach lifecycle callbacks to the owning sequence.

## Lifetime rules

- A destroyed `UnityEngine.Object` target kills a standalone tween automatically.
- For plain C# owners, call `Tween.Kill(owner)` explicitly during disposal.
- `Kill(complete: false)` preserves the current value. `Complete()` applies the final value and invokes completion
  callbacks.
- Infinite tweens never complete by themselves; kill them with the owner.
- Cancellation passed to an await method stops only the waiter. It does not silently kill the tween.
- Use stable IDs for replacing one logical animation and targets for owner-wide cleanup.
- `Tween.Pause`, `Tween.Resume`, `Tween.Complete`, and `Tween.Kill` control all active tweens for an owner. Use the
  `ById` variants for one logical animation.

Transform, RectTransform, CanvasGroup, Graphic, Image, SpriteRenderer, and Camera extensions cover common cases.
`TweenEffectExtensions` provides jump, punch, and deterministic shake effects.

This example belongs to the module-local `Demo` folder. Install optional demo dependencies from the module README;
runtime code does not depend on this example.