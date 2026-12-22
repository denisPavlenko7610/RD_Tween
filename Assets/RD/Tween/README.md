# RD Tween

A small tween library for Unity 6000.0 and newer. Tweens run on the main thread and start by themselves.

## Install

In **Window > Package Manager > + > Install package from git URL**:

```
https://github.com/denisPavlenko7610/RD_Tween.git?path=/Assets/RD/Tween
```

Or copy `Assets/RD/Tween` into your project. uGUI, TextMeshPro, UI Toolkit, audio and physics support compiles only
when the matching package or module is enabled. With your own asmdef, reference `RD.Tween`, plus `RD.Tween.UGUI` for
uGUI and TextMeshPro.

The demo scene `Demo/TweenExample.unity` opens only from a copy in `Assets`; Unity does not open scenes inside a git
package.

## Quick start

```csharp
using RDTween;

transform.MoveTo(target, 0.4f).SetEase(EaseType.OutCubic).OnComplete(Arrived);

Tween.Sequence()
    .Append(panel.ScaleTo(1f, 0.3f))
    .Join(group.FadeTo(1f, 0.2f))
    .AppendCallback(PlaySound);

await transform.ScaleTo(1.2f, 0.2f).SetLoops(2, TweenLoopType.Yoyo);
```

A tween dies with its Unity target. For pooled objects and plain C# owners, call `Tween.Kill(owner)` in `OnDisable`.

## Without code

Add **RD Tween / Tween Animation** to an object, pick what to animate (move, rotate, scale, anchored position, size,
fade, color, punch, shake or path) and press **Preview**. `From` starts at the given value and animates to the current
one. For a path, press **Add Point** and drag the handles in the Scene view. Buttons and events can call `Play`,
`PlayBackwards`, `Restart`, `Pause`, `Rewind` and `Kill`.

## Coming from DOTween

No `Init`, capacity, recycling or safe mode settings: delete them.

| DOTween | RD Tween |
| --- | --- |
| `DOMove`, `DOLocalMove`, `DOScale`, `DORotate` | `MoveTo`, `LocalMoveTo`, `ScaleTo`, `RotateTo` |
| `DOMoveX`, `DOAnchorPos`, `DOSizeDelta` | `MoveXTo`, `AnchoredPositionTo`, `SizeDeltaTo` |
| `DORotate(..., RotateMode.FastBeyond360)` | `RotateBy` |
| `DOFade`, `DOColor`, `DOFillAmount`, `DOValue` | `FadeTo`, `ColorTo`, `FillAmountTo`, `ValueTo` |
| `DOJump` | `JumpTo(target, duration, height)`, one jump |
| `DOPath` | `PathTo(points, duration)` |
| `DOPunchScale(v, d, vibrato)` | `PunchScale(v, d, vibrato)` |
| `DOShakePosition(d, strength)` | `ShakePosition(strength, d)`, strength comes first |
| `DOTween.To(getter, setter, end, d)` | `Tween.To(owner, getter, setter, end, d)` |
| `DOTween.Sequence()`, `Append`, `Join`, `Insert` | `Tween.Sequence()` and the same methods |
| `DOVirtual.DelayedCall` | `Tween.DelayedCall` |
| `SetEase(Ease.OutQuad)` (default) | `SetEase(EaseType.OutQuad)` (default) |
| `SetLoops(n, LoopType.Yoyo)` | `SetLoops(n, TweenLoopType.Yoyo)` |
| `SetUpdate(true)`, `timeScale` | `SetUpdate(unscaledTime: true)`, `SetSpeed` |
| `SetId`, `SetTarget`, `SetLink` | `SetTarget`; the Unity target already guards lifetime |
| `From()` | `From(startValue)`: pass the start explicitly |
| `DOTween.Kill(x)`, `transform.DOKill()` | `Tween.Kill(x)`, `Tween.Kill(transform)` |
| `Kill(true)` | `Kill(complete: true)` |
| `PlayForward`, `PlayBackwards`, `OnRewind` | `Play`, `PlayBackwards`, `OnRewound` |
| `WaitForCompletion()`, `AsyncWaitForCompletion()` | `await tween` |
| DOTweenAnimation | Tween Animation component |

Not included: blendable tweens, `DOText` string typing (`TypewriterTo` reveals the text already set), and
integrations with third-party assets.

## More

- [Reference](REFERENCE.md): timing, lifecycle, sequences, every extension.
- [Changelog](CHANGELOG.md)

## License

[Unity Asset Store EULA](LICENSE.md)
