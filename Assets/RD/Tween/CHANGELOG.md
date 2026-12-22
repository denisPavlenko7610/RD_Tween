# Changelog

## 2.0.0 (unreleased)

- Breaking: the `autoPlay` parameter is gone. In Play Mode tweens and sequences start by themselves.
  `Append`, `Join` and `Insert` take over any tween that has not advanced yet.
- Breaking: the namespace is now `RDTween` (was `RD.Tween`), so `Tween` no longer collides with it inside `RD.*`
  namespaces. Assembly names are unchanged.
- Breaking: `SetId` and the `*ById` methods are gone. Group with `SetTarget`.
- Breaking: `WaitForLoopsAsync` is gone. Set a finite loop count and await completion.
- Breaking: `TweenManager` is internal. Use the `Tween` facade.
- Breaking: `GotoNormalized` is gone. Use `Goto(progress * tween.Duration)`.
- Breaking: `Rewind` and `Restart` take no `play` argument.
- `Kill(complete: true)` is now `Complete()` followed by `Kill()`; callbacks may control the tween during it.
- New: `await tween`. `WaitForCompletionAsync` no longer polls every frame.
- Faster: built-in extensions start without closures (about 870 to 335 bytes per `MoveTo` in the Editor).
- New: `AppendCallback`, `InsertCallback`, `OnLoop`, `Incremental` loops, custom ease and `AnimationCurve`.
- New: single-axis tweens, uniform `ScaleTo`, `RotateBy`, `LocalRotateBy` and `int` tweens.
- New: extensions for Material, Light, AudioSource, Rigidbody, Rigidbody2D, Slider, ScrollRect and TextMeshPro.
- New: `PlayBackwards`, `OnRewound`, `SetSpeedBased`, `PathTo`, `LocalPathTo` and UI Toolkit extensions.
- New: `Tween Animation` component to set up tweens in the Inspector, with Edit Mode preview
  and path editing in the Scene view.
- New: `package.json` for installing from a git URL.
- Fixed: `SetDelay`, `SetLoops`, `OnComplete` and the other shared methods keep the concrete type, so
  `SetEase`, `From` and `Append` can follow them in a chain.

## 1.0.1

- New self-contained showcase demo in `Demo/TweenExample.unity`: 31 easing curves, game UI motion, transform effects,
  a live sequence timeline with playback controls, async/await flows and a 1k-25k tween stress test.
- Fixed: the 1.0.0 demo scene referenced a style sheet and panel settings that were not included in the package,
  so its UI did not appear.
- Test assemblies compile only when the Unity Test Framework package is installed.

## 1.0.0

- First public release.
