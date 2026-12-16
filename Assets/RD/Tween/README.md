# RD.Tween

RD.Tween animates values on Unity’s main thread.

## Install

Import the package into Unity 6000.0 or newer. Everything lands in `Assets/RD/Tween`; the small helper assembly
`RD.Tween.Internal` is bundled in `Tween/Foundation`. Requires the built-in UI module for CanvasGroup.
`Demo` and `Tests` are optional and can be deleted. `UGUI` builds only when `com.unity.ugui` is installed.
Open `Demo/TweenExample.unity` and press Play to see the demo. Release notes: [CHANGELOG](CHANGELOG.md).

Consumers with an asmdef can reference `RD.Tween.UGUI` for Graphic and Image extensions. The demo uses UI Toolkit.

## Start with a single tween

```csharp
using RD.Tween;

TweenCore move = transform.LocalMoveTo(destination, 0.4f)
    .SetEase(EaseType.OutCubic)
    .OnComplete(() => ShowArrival());

// In OnDisable, including when returning the owner to a pool.
move.Kill();
```

`Tween.To(target, getter, setter, endValue, duration, autoPlay)` supports `float`, `Vector2`, `Vector3`, `Color`
and `Quaternion`. For example, a relative float tween from 2 to 5 can be created without playing it immediately.

```csharp
float value = 0f;
var increase = Tween.To(this, () => value, v => value = v, 3f, 0.5f, autoPlay: false)
    .From(2f)
    .SetRelative()
    .SetEase(EaseType.Linear);
increase.Play();
```

The first evaluation reads the getter once. `From` selects an explicit interpolation start. Relative mode adds the
configured end value to this start. `Restart` reuses the captured baseline. After `Rewind()`, changing `From`
or relative mode recalculates the endpoints from that baseline. Create a new handle to capture a new baseline.

`EaseUtility.Evaluate(ease, t)` maps progress to an interpolation factor. It supports all 31 curves, clamps finite
input to 0–1 and rejects NaN and infinity. Linear, polynomial, sine, exponential, circular, bounce, back, and elastic
curves are available. Back and Elastic can overshoot. Interpolation uses unclamped blending and validates values
before writing. Quaternion input is normalized and zero quaternions are rejected. Relative rotation applies
`start * delta` and orientation uses `Quaternion.SlerpUnclamped`. Animate a scalar angle yourself when a full
360-degree turn or accumulated Euler motion is required.

## Time and lifecycle

```csharp
TweenCore pulse = transform.ScaleTo(transform.localScale * 1.1f, 0.2f)
    .SetDelay(0.1f)
    .SetSpeed(1.5f)
    .SetLoops(2, TweenLoopType.Yoyo)
    .SetUpdate(TweenUpdateType.Late, unscaledTime: true);
```

| API | Behavior |
| --- | --- |
| `Duration`, `Delay`, `TotalDuration` | One cycle, the initial delay, and the delay plus all cycles in seconds. Speed is a multiplier on advancing time. |
| `SetDelay`, `SetLoops`, `SetUpdate` | Configure before the first start or seek, or after rewind. |
| `SetSpeed` | Change speed while active. Zero holds the current value. |
| `SetUpdate(bool)`, `SetUpdate(TweenUpdateType, bool)` | Select Normal, Late, or Fixed and choose scaled or unscaled time. A clock change on a registered tween takes effect after the current frame. Fixed can run multiple times per frame. Unity stops calling FixedUpdate while physics is paused at time scale zero, including for unscaled tweens. The normal runner pass still checks Fixed tween targets. |
| `SetLoops(count, type)` | Restart repeats the forward cycle. Yoyo alternates forward and reverse. A count of 1 plays one cycle and −1 repeats indefinitely. A zero-duration infinite tween runs one instantaneous cycle at the end of its delay. |
| `Play()`, `Resume()` | Start Idle, resume Paused, restart Completed, or leave Playing as it is. Playing requires Play Mode. A killed handle cannot replay. |
| `Pause()` | Pause a Playing tween. The manager still tracks it and checks its target. |
| `Rewind(play: false)`, `Restart(play: true)` | Reset time, loop count and start notification. A prepared tween writes its initial sample. Registration supports paused tweens, including a manual seek. |
| `Goto(seconds, play: false)`, `GotoNormalized(progress, play: false)` | Silently sample the first cycle from its start through its endpoint, ignoring delay when selecting the sample. `Elapsed` includes the skipped delay. On the first-cycle endpoint the forward end value is visible and `LoopsDone` is 1. Subsequent playback continues from there. Zero-duration cycles are sampled together. |
| `Complete(withCallbacks: true)` | Synchronously sample the configured final loop endpoint. An infinite tween completes at its first forward endpoint. `false` suppresses its start and completion notifications. |
| `Kill(complete: false)` | Permanently stop and keep the last written value. The handle releases its target, ID and callbacks. `true` performs completion first and then kills. |
| `State`, `IsPlaying`, `IsPaused`, `IsActive`, `IsComplete`, `IsKilled` | State is Idle, Playing, Paused, Completed or Killed. Playing and Paused are active. |
| `Elapsed`, `LoopsDone`, `NormalizedPosition` | Elapsed time is accumulated in double precision. The loop count saturates at `int.MaxValue` and normalized position describes the sampled cycle, including Yoyo direction. Exact internal cycle boundaries display the outgoing cycle’s endpoint. |

At Play Mode runtime callbacks are `OnStart` on the first advancing sample after delay, `OnUpdate` after the setter,
then `OnComplete` after the final update and transition to Completed. A synchronous `Complete()` can emit
`OnStart` and `OnComplete` without `OnUpdate`. A pending start notification is preserved by a silent seek and
can fire when playback advances or explicit completion requests callbacks. `OnKill` is emitted once after entering
Killed. A callback may control its tween. A committed control operation supersedes the outer operation, so a final
`OnUpdate` can pause completion and `OnComplete` can restart the tween. Recursive delivery of the same notification
is suppressed while its subscribers are running. During `Kill(complete: true)`, plain `Kill()` can still stop
completion and repeated `Kill(true)` is ignored. Other controls during that forced completion throw.

Notifications visit a snapshot of subscribers in order and log exceptions individually. Additions take effect on
the next dispatch. Killing the tween stops remaining start, update or completion subscribers. The only supported
control from a getter or setter of the same tween is `Kill()` without completion. If validation or sampling throws,
the handle is killed. Synchronous callers receive the exception and the runner logs update failures.

## Sequences

```csharp
TweenSequence sequence = Tween.Sequence()
    .Append(transform.LocalMoveTo(waypoint, 0.5f, autoPlay: false))
    .Append(transform.LocalMoveTo(destination, 0.5f, autoPlay: false))
    .Join(sprite.FadeTo(1f, 0.25f, autoPlay: false))
    .AppendInterval(0.15f);
sequence.SetTarget(this).Play();
```

`Append` starts at the current end. `Join` uses the latest append position, including an appended interval, or zero
if there is no append. `Insert(seconds, tween)` places an item at an explicit time. All three take ownership of an
idle tween from the same manager. You can nest an idle sequence, which then becomes immutable. Children retain their
configured delay, interpolation and target lifetime. The sequence supplies their clock and callbacks. Children must
use default speed and update settings, one loop, and no ID or callbacks. Set their configuration before inserting them.
You can inspect a child handle, but use its root to control or await it. Children are Paused when owned, Completed
when the root completes, and Killed when the root is killed. Seeking or replay returns owned children to Paused.

At each activation boundary, earlier children are sampled at that time before the next child captures its start.
This also applies to direct seeks past several children. A delayed child starts at item time plus delay. A
zero-duration child applies its endpoint at its start. When moving backward, the sequence restores the saved values
of crossed children in reverse order before sampling the remaining prefix. Nested children are ordered by their
absolute activation time. Ties follow authored order, with a nested sequence’s items kept in their authored order
for equal activation times.

If children write the same property during overlapping times, the later active child wins and keeps writing its
endpoint after it finishes. At equal start times the child authored later wins. The algorithm works with independent
property getters and setters that assign the supplied values. Avoid external writes to the same properties while a
sequence owns them. Setter side effects may run at boundary samples and during restoration. Large seeks and the first
visit to many child boundaries require extra sampling. The sequence stores timeline offsets in double precision and
exposes a float duration rounded up to cover its end.

## Grouping, owners and DI

`Target` groups by reference identity. Boxing the same value on two calls produces different targets. `Id` groups
by value equality and can match several tweens. `SetTarget` replaces the group key while the factory’s original Unity
target remains a lifetime guard. A destroyed original Unity object, group target, or child target kills the active
root, even while paused. For ordinary C# objects and pooled owners, kill their handles explicitly during teardown or
`OnDisable`. Use a fresh handle when reusing an object that needs a fresh baseline. Tween handles are never pooled.

```csharp
TweenCore fade = sprite.FadeTo(0f, 0.2f).SetId("hud.fade");
Tween.PauseById("hud.fade");
Tween.ResumeById("hud.fade");
fade.Kill();
```

The static facade and independent managers offer `Kill`, `Pause`, `Resume` and `Complete` by target and their
`ById` variants. `KillAll`, `PauseAll` and `ResumeAll` work across all targets in one manager.
`IsTweening`, `IsTweeningId` and `ActiveCount` include registered Playing and Paused tweens. Group operations
return the count of matching handles on which the requested operation was invoked. They exclude completed handles,
killed handles, and sequence-owned children.

```csharp
using var tweens = new TweenManager();
TweenCore pulse = tweens.To(transform, () => transform.localScale, v => transform.localScale = v,
    transform.localScale * 1.1f, 0.2f);
tweens.Kill(transform);
```

The code that owns an independent manager can pass it into a service constructor and dispose it when its scope
ends. See `Demo/TweenCompositionExample.cs` for constructor injection. The default manager and its runner are lazy.
`Dispose()` is repeatable and kills the manager’s active tweens. `IsDisposed` reports teardown. Queries return zero or
false after disposal. Mutating manager operations and replay of its handles fail. External destruction of a runner
disposes that manager. The static facade can create a fresh default manager on subsequent use during Play Mode. During shutdown its group operations return zero and creating a tween fails.
`DelayedCall(delay, callback)` schedules a one-shot callback on the manager’s clock and returns a handle.

## Waiting

```csharp
async Awaitable FadeAsync(SpriteRenderer sprite, CancellationToken token)
{
    TweenCore fade = sprite.FadeTo(0f, 0.25f);
    await fade.WaitForCompletionAsync(token);
}
```

`WaitForCompletionAsync` observes the next completion or kill, even if a completion callback immediately restarts
the tween. `WaitForLoopsAsync(count, token)` also returns when an observed loop count reaches the requested value.
A terminal state releases loop waits for counts above the configured maximum. An already terminal handle returns
immediately. These methods observe on Unity’s main thread once per frame and support multiple independent waiters.
A cancellation token cancels only its own wait, including when already cancelled at entry. For Idle, Paused,
infinite, or zero-speed playback, provide cancellation or arrange eventual playback or teardown. Await the root
sequence.

## Extensions and effects

| Object | Public extension methods |
| --- | --- |
| Transform | `MoveTo`, `LocalMoveTo`, `ScaleTo`, `RotateTo` with Quaternion or Euler input, `LocalRotateTo` |
| RectTransform | `AnchoredPositionTo`, `SizeDeltaTo` |
| CanvasGroup | `FadeTo` |
| Graphic, Image | `ColorTo`, `FadeTo` and `FillAmountTo` in optional `RD.Tween.UGUI` |
| SpriteRenderer | `ColorTo`, `FadeTo` |
| Camera | `BackgroundColorTo` |

The extensions use the default manager and play by default. Pass `autoPlay: false` for sequence children. Refer to
`TweenUGUIExtensions` if calling the uGUI methods explicitly by class name. Use the appropriate Rigidbody API
for dynamic physics bodies. For UI Toolkit, use typed property tweens with a view owner and kill them when the view
detaches. The demo implements that lifetime.

```csharp
Tween.Sequence()
    .Append(transform.LocalJumpTo(destination, 0.5f, height: 1f, autoPlay: false))
    .Append(transform.PunchLocalPosition(Vector3.up * 0.2f, 0.3f, autoPlay: false))
    .Join(camera.transform.ShakeLocalPosition(Vector3.one * 0.05f, 0.3f, seed: 27, autoPlay: false))
    .Play();
```

`JumpTo` and `LocalJumpTo` add an arc to a position tween. `PunchPosition`, `PunchLocalPosition`, `PunchScale` and
`PunchRotation` add a decaying oscillation. `ShakePosition` accepts scalar or vector strength. The other variants are
`ShakeLocalPosition`, `ShakeScale` and `ShakeRotation`. Shake starts and ends at rest. The same seed and configuration
produce the same samples without using Unity’s global random state. Vibrato ranges from 1 to 4096. Complete and Yoyo
return punches and shakes to their baseline. Local variants follow a moving parent. World variants write a
world-space trajectory.

## Implementation and cost

`Tween` is the static facade. `TweenManager` owns registration, group control and a lazy `TweenRunner` that drives
Normal, Late and Fixed updates. `TweenCore` owns state, progress, notifications and lifetime. `TweenTiming` computes
cycle phase arithmetically. `PropertyTween<T>` captures endpoints and samples typed values. `TweenSequence` composes
owned tweens. `DelayTween` provides timer-only playback. `JumpTween`, the punch and shake classes, `PunchCurve` and
`ShakeSamples` implement the feedback effects. `TweenArguments` checks values and `TweenAwaitableExtensions`
provides cancellable waits.

The manager visits more recently registered handles first on each pass and retains their relative order when compacting terminal
entries. Handles registered during a pass first become eligible on the next pass. Custom subclasses of `TweenCore` should keep duration stable and check `CanWriteValue` after calling user code before a write. The runner scans the registered
list once per Unity update mode. Creation, delegate attachments, completion notification snapshots, and first sequence preparation allocate. Setter
costs depend on the consumer. The explicit `TweenWorkloadMeasurements` Play Mode fixture reports managed creation,
first sample, steady-state update, mass completion and kill costs for standalone tweens and short sequences.

Open `Demo/TweenExample.unity` for the showcase (easings, UI motion, transforms, sequences, async and a stress test)
and see `Demo/README.md` for what each tab shows.
