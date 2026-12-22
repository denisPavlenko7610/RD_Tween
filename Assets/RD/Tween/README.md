# RD.Tween

RD.Tween animates values on Unity’s main thread.

## Install

Import the package into Unity 6000.0 or newer. Everything lands in `Assets/RD/Tween`; the small helper assembly
`RD.Tween.Internal` is bundled in `Tween/Foundation`. Requires the built-in UI module for CanvasGroup. Audio and physics extensions compile when those modules are
enabled.
`Demo` and `Tests` are optional and can be deleted. `UGUI` builds only when `com.unity.ugui` is installed.
Open `Demo/TweenExample.unity` and press Play to see the demo. Release notes: [CHANGELOG](CHANGELOG.md).

Consumers with an asmdef can reference `RD.Tween.UGUI` for Graphic and Image extensions. The demo uses UI Toolkit.

## Without code

Add **RD Tween / Tween Animation** to an object, pick what to animate (move, rotate, scale, anchored position, size,
fade, color, punch, shake or path) and press Play. `From` starts at the given value and animates to the current one, which
suits appear animations. Buttons and events can call `Play`, `PlayBackwards`, `Restart`, `Pause`, `Rewind` and `Kill`.
Values are read when the animation is first played; changing the Inspector afterwards does not rebuild it.

For **Path**, press **Add Point** and drag the numbered handles in the Scene view. Points are local positions;
with `Relative` they move together with the object.

**Preview** plays the selected animations in Edit Mode without `OnComplete`, then restores the objects. It also stops
on save, on entering Play Mode, on recompile and when the selection changes.

## Start with a single tween

```csharp
using RDTween;

TweenCore move = transform.LocalMoveTo(destination, 0.4f)
    .SetEase(EaseType.OutCubic)
    .OnComplete(() => ShowArrival());

// In OnDisable, including when returning the owner to a pool.
move.Kill();
```

`Tween.To(target, getter, setter, endValue, duration)` supports `int`, `float`, `Vector2`, `Vector3`, `Color`
and `Quaternion`. In Play Mode every tween and sequence starts by itself on the next update; call `Pause()` to hold it.
For example, a relative float tween from 2 to 5:

```csharp
float value = 0f;
var increase = Tween.To(this, () => value, v => value = v, 3f, 0.5f)
    .From(2f)
    .SetRelative()
    .SetEase(EaseType.Linear);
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
| `Rewind()`, `Restart()` | Pause at the start, or play again from it. Both reset time, loop count and start notification. A prepared tween writes its initial sample. Registration supports paused tweens, including a manual seek. |
| `Goto(seconds, play: false)` | For progress from 0 to 1 pass `progress * tween.Duration`. Silently sample the first cycle from its start through its endpoint, ignoring delay when selecting the sample. `Elapsed` includes the skipped delay. On the first-cycle endpoint the forward end value is visible and `LoopsDone` is 1. Subsequent playback continues from there. Zero-duration cycles are sampled together. |
| `Complete(withCallbacks: true)` | Synchronously sample the configured final loop endpoint. An infinite tween completes at its first forward endpoint. `false` suppresses its start and completion notifications. |
| `Kill(complete: false)` | Permanently stop and keep the last written value. The handle releases its target, ID and callbacks. `true` calls `Complete()` first. |
| `State`, `IsPlaying`, `IsPaused`, `IsActive`, `IsComplete`, `IsKilled` | State is Idle, Playing, Paused, Completed or Killed. Playing and Paused are active. |
| `Elapsed`, `LoopsDone`, `NormalizedPosition` | Elapsed time is accumulated in double precision. The loop count saturates at `int.MaxValue` and normalized position describes the sampled cycle, including Yoyo direction. Exact internal cycle boundaries display the outgoing cycle’s endpoint. |

At Play Mode runtime callbacks are `OnStart` on the first advancing sample after delay, `OnUpdate` after the setter,
then `OnComplete` after the final update and transition to Completed. A synchronous `Complete()` can emit
`OnStart` and `OnComplete` without `OnUpdate`. A pending start notification is preserved by a silent seek and
can fire when playback advances or explicit completion requests callbacks. `OnKill` is emitted once after entering
Killed. A callback may control its tween. A committed control operation supersedes the outer operation, so a final
`OnUpdate` can pause completion and `OnComplete` can restart the tween. Recursive delivery of the same notification
is suppressed while its subscribers are running.

Notifications visit a snapshot of subscribers in order and log exceptions individually. Additions take effect on
the next dispatch. Killing the tween stops remaining start, update or completion subscribers. The only supported
control from a getter or setter of the same tween is `Kill()` without completion. If validation or sampling throws,
the handle is killed. Synchronous callers receive the exception and the runner logs update failures.

## Sequences

```csharp
TweenSequence sequence = Tween.Sequence()
    .Append(transform.LocalMoveTo(waypoint, 0.5f))
    .Append(transform.LocalMoveTo(destination, 0.5f))
    .Join(sprite.FadeTo(1f, 0.25f))
    .AppendInterval(0.15f);
sequence.SetTarget(this);
```

`Append` starts at the current end. `Join` uses the latest append position, including an appended interval, or zero
if there is no append. `Insert(seconds, tween)` places an item at an explicit time. All three take ownership of an
tween that has not advanced yet, so build a sequence in the same frame
as its children. You can nest such a sequence, which then becomes immutable. Children retain their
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

### Callbacks inside a sequence

```csharp
Tween.Sequence()
    .Append(panel.ScaleTo(1f, 0.3f))
    .AppendCallback(PlaySound)
    .InsertCallback(0.1f, SpawnParticles)
    .Append(panel.ScaleTo(1.05f, 0.1f));
```

Callbacks run when playback passes their time, on every loop and in both Yoyo directions, and on `Complete()`.
`Goto` and `Rewind` are silent. A tween that starts where a callback sits captures the value the callback left.

## Loops, easing and more properties

- `SetLoops(count, TweenLoopType.Incremental)` continues each cycle from the previous end. Property tweens only.
- `OnLoop` runs after every finished cycle.
- `SetEase` also accepts an `AnimationCurve` or a `Func<float, float>`.
- Single axes: `MoveXTo`, `LocalMoveYTo`, `ScaleZTo`, `AnchoredPositionXTo` and so on. `ScaleTo(1.2f, ...)` is uniform.
- `RotateBy` and `LocalRotateBy` keep every revolution, so `new Vector3(0, 720, 0)` spins twice.
- `Tween.To` also animates `int`.

## Backwards, speed and paths

```csharp
TweenCore hover = button.ScaleTo(1.1f, 0.15f);
hover.Pause();
hover.Play();          // pointer enters
hover.PlayBackwards(); // pointer leaves

transform.MoveTo(target, 5f).SetSpeedBased();               // 5 units per second
transform.PathTo(new[] { a, b, c }, 2f).SetEase(EaseType.Linear); // smooth curve from the current position
```

- `PlayBackwards` returns from the current point to the start, pauses there, runs `OnRewound` and resumes `await`.
  `Play` goes forward again and `Resume` keeps the direction. Sequence callbacks do not run backwards.
- `SetSpeedBased` turns the duration argument into units (or degrees) per second, measured when you call it.
- `PathTo` and `LocalPathTo` draw a Catmull-Rom curve, or straight lines with `smooth: false`, at an even pace.
  Eases that overshoot are clamped to the path.

## Grouping and owners

`Target` groups by reference identity. Boxing the same value on two calls produces different targets. `SetTarget`
replaces the group key while the factory's original Unity target remains a lifetime guard. A destroyed original Unity
object, group target, or child target kills the active root, even while paused. For ordinary C# objects and pooled
owners, kill their handles explicitly during teardown or `OnDisable`. Use a fresh handle when reusing an object that
needs a fresh baseline. Tween handles are never pooled.

```csharp
sprite.FadeTo(0f, 0.2f).SetTarget(hud);
Tween.Pause(hud);
Tween.Resume(hud);
Tween.Kill(hud);
```

`Tween` offers `Kill`, `Pause`, `Resume` and `Complete` by target, and `KillAll`, `PauseAll` and `ResumeAll` for every
tween. `IsTweening` and `ActiveCount` include registered Playing and Paused tweens. Group operations return the count of
matching handles on which the requested operation was invoked. They exclude completed handles, killed handles, and
sequence-owned children. During shutdown group operations return zero and creating a tween fails.
`Tween.DelayedCall(delay, callback)` schedules a one-shot callback and returns a handle.

## Waiting

```csharp
async Awaitable FadeAsync(SpriteRenderer sprite, CancellationToken token)
{
    await sprite.FadeTo(0f, 0.25f);
    await sprite.FadeTo(1f, 0.25f).WaitForCompletionAsync(token);
}
```

`await tween` resumes when the tween completes or is killed, even if a completion callback immediately restarts it.
It does not poll: the continuation runs on the main thread right after the completion or kill callbacks. An already
finished handle resumes immediately. `WaitForCompletionAsync(token)` adds cancellation, which ends only that wait.
For Idle, Paused, infinite, or zero-speed playback, provide cancellation or arrange eventual playback or teardown.
Await the root sequence, not its children; an awaited tween cannot be added to a sequence.

## Extensions and effects

| Object | Public extension methods |
| --- | --- |
| Transform | `MoveTo`, `LocalMoveTo`, `ScaleTo`, `RotateTo` with Quaternion or Euler input, `LocalRotateTo` |
| RectTransform | `AnchoredPositionTo`, `SizeDeltaTo` |
| CanvasGroup | `FadeTo` |
| Graphic, Image | `ColorTo`, `FadeTo` and `FillAmountTo` in optional `RD.Tween.UGUI` |
| SpriteRenderer | `ColorTo`, `FadeTo` |
| Material | `ColorTo`, `FadeTo`, `ColorTo(property)`, `FloatTo(property)`. `renderer.material` is a copy, `sharedMaterial` changes the asset |
| Light | `ColorTo`, `IntensityTo` |
| AudioSource | `VolumeTo`, `PitchTo` |
| Rigidbody, Rigidbody2D | `MoveTo`, `RotateTo` through `MovePosition`/`MoveRotation`; add `SetUpdate(TweenUpdateType.Fixed)` |
| Slider, ScrollRect | `ValueTo`; `ScrollTo`, `ScrollHorizontalTo`, `ScrollVerticalTo` |
| VisualElement | `FadeTo`, `TranslateTo`, `ScaleTo`, `RotateTo`, `ColorTo`, `BackgroundColorTo`; kill them with the view |
| TMP_Text | `TypewriterTo`, `CountTo(from, to, duration, format)`; color and fade come from Graphic |
| Camera | `BackgroundColorTo` |

The extensions use the default manager. Refer to
`TweenUGUIExtensions` if calling the uGUI methods explicitly by class name. Use the appropriate Rigidbody API
for dynamic physics bodies. For UI Toolkit, call `Tween.Kill(element)` when the view
detaches. The demo implements that lifetime.

```csharp
Tween.Sequence()
    .Append(transform.LocalJumpTo(destination, 0.5f, height: 1f))
    .Append(transform.PunchLocalPosition(Vector3.up * 0.2f, 0.3f))
    .Join(camera.transform.ShakeLocalPosition(Vector3.one * 0.05f, 0.3f, seed: 27));
```

`JumpTo` and `LocalJumpTo` add an arc to a position tween. `PunchPosition`, `PunchLocalPosition`, `PunchScale` and
`PunchRotation` add a decaying oscillation. `ShakePosition` accepts scalar or vector strength. The other variants are
`ShakeLocalPosition`, `ShakeScale` and `ShakeRotation`. Shake starts and ends at rest. The same seed and configuration
produce the same samples without using Unity’s global random state. Vibrato ranges from 1 to 4096. Complete and Yoyo
return punches and shakes to their baseline. Local variants follow a moving parent. World variants write a
world-space trajectory.

## Implementation and cost

`Tween` is the static facade. The internal `TweenManager` owns registration, group control and a lazy `TweenRunner` that drives
Normal, Late and Fixed updates. `TweenCore` owns state, progress, notifications and lifetime. `TweenTiming` computes
cycle phase arithmetically. `PropertyTween<T>` captures endpoints and samples typed values. `TweenSequence` composes
owned tweens. `DelayTween` provides timer-only playback. `EffectTween<T>` drives jump, punch and shake, and
`ShakeSamples` generates the seeded shake path. `TweenArguments` checks values and `TweenAwaitableExtensions`
provides cancellable waits.

The manager visits more recently registered handles first on each pass and retains their relative order when compacting terminal
entries. Handles registered during a pass first become eligible on the next pass. Custom subclasses of `TweenCore` should keep duration stable and check `CanWriteValue` after calling user code before a write. The runner scans the registered
list once per Unity update mode. Creation, delegate attachments, completion notification snapshots, and first sequence preparation allocate. Setter
costs depend on the consumer. The explicit `TweenWorkloadMeasurements` Play Mode fixture reports managed creation,
first sample, steady-state update, mass completion and kill costs for standalone tweens and short sequences.

Open `Demo/TweenExample.unity` for the showcase (easings, UI motion, transforms, sequences, async and a stress test)
and see `Demo/README.md` for what each tab shows.
