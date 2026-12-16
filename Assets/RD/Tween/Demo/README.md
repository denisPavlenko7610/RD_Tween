# Tween showcase

Open `TweenExample.unity` and enter Play Mode. The scene is self-contained: the UI is built in code
(`Showcase/ShowcaseController.cs`) and styled by `Showcase/Showcase.uss`; 3D content is created at runtime. It works in
the Built-in Render Pipeline and URP. Enable **Auto tour** in the sidebar to cycle through the tabs.

| Tab | What it shows |
| --- | --- |
| Easings | All 31 `EaseType` curves, each driven by its own tween on one looping sequence. Click a curve to inspect it. |
| UI motion | Reward popup with staggered items, coin counter, XP bar, toast and screen shake built from sequences. |
| Transforms & effects | `LocalMoveTo`, `Tween.To` on any value, `ScaleTo` + color, `LocalJumpTo`, `PunchScale`, `ShakeLocalPosition`. |
| Sequences & lifecycle | `Append`, `Join`, `Insert`, `AppendInterval` on a live timeline; Play, Pause, Rewind, Complete, Kill, speed and loops. |
| async / await | A top-to-bottom flow with `WaitForCompletionAsync` and `WaitForLoopsAsync`, plus safe cancellation. |
| Stress test | 1 000 to 25 000 independent `Vector3` tweens drawn with GPU instancing, with frame time and GC statistics. |

Every page passes itself as the tween target and calls `Tween.Kill(this)` when it is hidden, so switching tabs never
leaves animations running.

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