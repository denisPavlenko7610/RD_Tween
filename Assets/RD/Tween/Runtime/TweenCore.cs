using System;
using UnityEngine;
using RDTween.Internal;

namespace RDTween
{
	public abstract class TweenCore
	{
		private bool _prepared;
		private bool _started;
		private bool _configurationLocked;
		private TweenSequence _owner;
		private bool _sequenceOwned;
		private UnityEngine.Object _lifetimeTarget;
		private bool _busy;
		private bool _cleanedUp;
		private int _revision;
		private Notification _notifications;

		[Flags]
		private enum Notification
		{
			Start = 1,
			Update = 2,
			Complete = 4,
			Kill = 8,
			Loop = 16,
			Rewound = 32
		}
		private double _activeTime;
		private double _delayTime;

		private Action[] _onStart;
		private Action[] _onUpdate;
		private Action _onComplete;
		private Action[] _onKill;
		private Action[] _onLoop;
		private Action[] _onRewound;
		private Action _continuations;

		private const int InfiniteLoops = -1;

		public abstract float Duration { get; }

		public float Delay { get; private set; }

		public float Speed { get; private set; } = 1f;

		public int Loops { get; private set; } = 1;

		public int LoopsDone { get; private set; }

		public TweenLoopType LoopType { get; private set; } = TweenLoopType.Restart;

		public TweenUpdateType UpdateType { get; private set; } = TweenUpdateType.Normal;

		public bool IsUnscaledTime { get; private set; }

		public TweenState State { get; private set; } = TweenState.Idle;

		public bool IsPlaying => State == TweenState.Playing;

		public bool IsPaused => State == TweenState.Paused;

		// True while playing towards the start.
		public bool IsBackwards { get; private set; }

		public bool IsComplete => State == TweenState.Completed;

		public bool IsKilled => State == TweenState.Killed;

		public bool IsActive => State is TweenState.Playing or TweenState.Paused;

		public object Target { get; private set; }

		public double Elapsed => _delayTime + _activeTime;

		public double TotalDuration => ActiveDuration + Delay;

		public float NormalizedPosition { get; private set; }

		internal TweenManager Manager { get; set; }

		internal bool IsSequenceOwned => _sequenceOwned;

		internal bool HasPrepared => _prepared;

		internal bool IsRegistered { get; set; }

		internal long RegistrationPass { get; set; }

		internal bool IsEvaluating => _busy;

		internal int? UpdateChangeFrame { get; private set; }

		internal bool EvaluationCancelled => IsKilled || (_owner?.EvaluationCancelled ?? false);

		private double ActiveDuration => GetActiveDuration(Duration);

		protected TweenCore(object target = null)
		{
			Target = target;
			_lifetimeTarget = target as UnityEngine.Object;
		}

		public TweenCore SetDelay(float delay)
		{
			EnsureCanConfigure();

			if (!ModuleMath.IsFinite(delay) || delay < 0f)
			{
				throw new ArgumentOutOfRangeException(nameof(delay));
			}

			Delay = delay;
			_delayTime = Math.Min(_delayTime, delay);

			return this;
		}

		public TweenCore SetSpeed(float speed)
		{
			if (!ModuleMath.IsFinite(speed) || speed < 0f)
			{
				throw new ArgumentOutOfRangeException(nameof(speed));
			}

			EnsureMutable();

			Speed = speed;

			return this;
		}

		public TweenCore SetLoops(int loops, TweenLoopType loopType = TweenLoopType.Restart)
		{
			EnsureCanConfigure();

			if (loops != InfiniteLoops && loops < 1)
			{
				throw new ArgumentOutOfRangeException(
					nameof(loops),
					loops,
					"Loops must be positive or -1 for infinite."
				);
			}

			if (!Enum.IsDefined(typeof(TweenLoopType), loopType))
			{
				throw new ArgumentOutOfRangeException(nameof(loopType));
			}

			if (loopType == TweenLoopType.Incremental && !SupportsIncremental)
			{
				throw new InvalidOperationException("Incremental loops need a property tween.");
			}

			Loops = loops;

			LoopType = loopType;

			return this;
		}

		public TweenCore SetUpdate(TweenUpdateType updateType, bool unscaledTime = false)
		{
			EnsureCanConfigure();

			if (!Enum.IsDefined(typeof(TweenUpdateType), updateType))
			{
				throw new ArgumentOutOfRangeException(nameof(updateType));
			}

			if (IsRegistered && Application.isPlaying && (UpdateType != updateType || IsUnscaledTime != unscaledTime))
			{
				UpdateChangeFrame = Time.frameCount;
			}

			UpdateType = updateType;

			IsUnscaledTime = unscaledTime;

			return this;
		}

		public TweenCore SetUpdate(bool unscaledTime)
		{
			return SetUpdate(TweenUpdateType.Normal, unscaledTime);
		}

		// For factories whose state object differs from the object that owns the tween.
		internal void Own(UnityEngine.Object owner)
		{
			Target = owner;
			_lifetimeTarget = owner;
		}

		public TweenCore SetTarget(object target)
		{
			EnsureMutable();

			Target = target;

			return this;
		}

		public TweenCore OnStart(Action callback) => AttachCallback(ref _onStart, callback);

		public TweenCore OnUpdate(Action callback) => AttachCallback(ref _onUpdate, callback);

		public TweenCore OnComplete(Action callback)
		{
			ValidateCallback(callback);
			_onComplete += callback;
			return this;
		}

		public TweenCore OnKill(Action callback) => AttachCallback(ref _onKill, callback);

		// Called when PlayBackwards reaches the start.
		public TweenCore OnRewound(Action callback) => AttachCallback(ref _onRewound, callback);

		// Called after every finished cycle, including the last one before OnComplete.
		public TweenCore OnLoop(Action callback) => AttachCallback(ref _onLoop, callback);

		// Plays towards the end; a completed tween starts over.
		public TweenCore Play()
		{
			EnsureMutable();
			if (IsComplete)
			{
				return Restart();
			}

			IsBackwards = false;
			return Run();
		}

		// Plays from the current point back to the start, then pauses there.
		public TweenCore PlayBackwards()
		{
			EnsureMutable();
			IsBackwards = true;
			if (IsComplete)
			{
				if (this is TweenSequence sequence)
				{
					sequence.SetChildrenCompleted(false);
				}

				State = TweenState.Paused;
			}

			return Run();
		}

		private TweenCore Run()
		{
			if (!IsPlaying && CheckTargets())
			{
				Register(play: true);
				State = TweenState.Playing;
				_revision++;
			}

			return this;
		}

		public TweenAwaiter GetAwaiter()
		{
			if (IsSequenceOwned)
			{
				throw new InvalidOperationException("Await the owning sequence instead of its child tween.");
			}

			return new TweenAwaiter(this);
		}

		internal void AddContinuation(Action continuation) => _continuations += continuation;

		internal void RemoveContinuation(Action continuation) => _continuations -= continuation;

		// Factories start tweens right away. Outside Play Mode there is no runner, so the tween stays Idle.
		internal void AutoPlay()
		{
			if (Application.isPlaying)
			{
				Play();
			}
		}

#if UNITY_EDITOR
		// Lets the editor drive an Idle tween with Tick; there is no runner outside Play Mode.
		internal void BeginPreview() => State = TweenState.Playing;
#endif

		public TweenCore Pause()
		{
			EnsureMutable();
			if (IsPlaying)
			{
				State = TweenState.Paused;
				_revision++;
			}

			return this;
		}

		// Continues in the direction it was paused in.
		public TweenCore Resume()
		{
			EnsureMutable();
			return IsComplete ? Restart() : Run();
		}

		public TweenCore Kill(bool complete = false)
		{
			EnsureStandalone();
			if (complete)
			{
				Complete();
			}

			KillInternal();
			return this;
		}

		public TweenCore Complete(bool withCallbacks = true)
		{
			EnsureStandalone();
			if (!IsKilled && !IsComplete)
			{
				EnsureMutable();
				CompleteInternal(withCallbacks);
			}

			return this;
		}

		// Pauses at the start.
		public TweenCore Rewind() => ResetToStart(play: false);

		// Plays again from the start.
		public TweenCore Restart() => ResetToStart(play: true);

		private TweenCore ResetToStart(bool play)
		{
			EnsureMutable();
			if (CheckTargets())
			{
				Register(play);
				IsBackwards = false;
				CurrentCycle = 0;
				if (_prepared && !Sample(0d))
				{
					return this;
				}

				_started = false;
				_configurationLocked = false;
				if (this is TweenSequence sequence)
				{
					sequence.SetChildrenCompleted(false);
				}

				SetProgress(0d, 0d, 0, 0d);
				ResetTimelineCursor(0d);
				State = play ? TweenState.Playing : TweenState.Paused;
				_revision++;
			}

			return this;
		}

		public TweenCore Goto(float time, bool play = false)
		{
			TweenArguments.ValidateFinite(time, nameof(time));
			return Seek(Math.Clamp((double)time, 0d, Duration), play);
		}

		private TweenCore Seek(double time, bool play)
		{
			EnsureMutable();
			if (!CheckTargets())
			{
				throw new MissingReferenceException("A tween target was destroyed.");
			}

			IsBackwards = false;
			Register(play);
			double position = Duration == 0f ? TweenTiming.Position(0d, Duration, Loops, LoopType) : time / Duration;
			CurrentCycle = 0;
			if (Prepare() && Sample(position))
			{
				if (IsComplete)
				{
					_started = false;
				}

				_configurationLocked = true;
				SetProgress(Delay, time, Duration == 0f ? TweenTiming.EffectiveLoops(Duration, Loops) : time >= Duration ? 1 : 0, position);
				if (this is TweenSequence sequence)
				{
					sequence.SetChildrenCompleted(false);
				}

				ResetTimelineCursor(time);
				State = play ? TweenState.Playing : TweenState.Paused;
				_revision++;
			}

			return this;
		}

		internal void Tick(float deltaTime)
		{
			if (!IsActive || !CheckTargets() || !IsPlaying)
			{
				return;
			}

			TweenArguments.ValidateDuration(deltaTime);
			double delta = deltaTime * (double)Speed;
			if (delta <= 0d)
			{
				return;
			}

			double remainingDelay = Delay - _delayTime;
			if (delta < remainingDelay)
			{
				_delayTime += delta;
				return;
			}

			if (IsBackwards)
			{
				TickBackwards(delta);
				return;
			}

			float duration = Duration;
			double end = GetActiveDuration(duration);
			double next = Math.Min(end, _activeTime + delta - remainingDelay);
			_delayTime = Delay;
			int revision = _revision;
			if (!_started && (!Start(withCallbacks: true) || revision != _revision))
			{
				return;
			}

			double position = Loops == 1 && duration > 0f
				? next / duration
				: TweenTiming.Position(next, duration, Loops, LoopType);
			CurrentCycle = CycleAt(next, duration);
			if (!Advance(next, position, withCallbacks: true))
			{
				return;
			}

			int previousLoops = LoopsDone;
			int completed = Loops == 1 ? (next >= end ? 1 : 0) : TweenTiming.LoopsDone(next, duration, Loops);
			SetProgress(Delay, next, completed, position);
			Notify(_onUpdate, Notification.Update);
			NotifyLoops(completed - previousLoops, revision);
			if (revision == _revision && ((_onUpdate == null && _onLoop == null) || CheckTargets()) && next >= end)
			{
				Finish(withCallbacks: true);
			}
		}

		private void TickBackwards(double delta)
		{
			float duration = Duration;
			double next = Math.Max(0d, _activeTime - delta);
			double position = TweenTiming.Position(next, duration, Loops, LoopType);
			if (duration == 0f)
			{
				position = 0d;
			}

			int revision = _revision;
			if (_prepared)
			{
				CurrentCycle = CycleAt(next, duration);
				if (!Advance(next, position, withCallbacks: false))
				{
					return;
				}

				SetProgress(_delayTime, next, TweenTiming.LoopsDone(next, duration, Loops), position);
				Notify(_onUpdate, Notification.Update);
			}

			if (revision != _revision || !CheckTargets() || next > 0d)
			{
				return;
			}

			State = TweenState.Paused;
			IsBackwards = false;
			_revision++;
			Action continuations = _continuations;
			_continuations = null;
			Notify(_onRewound, Notification.Rewound);
			continuations?.Invoke();
		}

		internal bool CheckTargets()
		{
			if (!(Manager?.IsDisposed ?? false) && !HasDestroyedTarget())
			{
				return true;
			}

			KillOwningSequence();
			return false;
		}

		private void KillOwningSequence()
		{
			if (_owner != null)
			{
				_owner.KillOwningSequence();
			}
			else
			{
				KillInternal();
			}
		}

		internal virtual bool HasDestroyedTarget()
		{
			return (!ReferenceEquals(_lifetimeTarget, null) && _lifetimeTarget == null)
				|| (!ReferenceEquals(_lifetimeTarget, Target) && IsDestroyed(Target));
		}

		internal void KillFromManager() => KillInternal();

		internal void AttachToSequence(TweenSequence owner)
		{
			bool untouched = State == TweenState.Idle || (IsActive && !_prepared && !_configurationLocked && Elapsed == 0d);
			if (!untouched || IsSequenceOwned || _continuations != null)
			{
				throw new InvalidOperationException("A sequence requires an unowned tween that has not started advancing.");
			}

			if (Loops != 1 || Speed != 1f || UpdateType != TweenUpdateType.Normal || IsUnscaledTime)
			{
				throw new InvalidOperationException("Child tweens inherit the sequence clock and cannot have loops.");
			}

			if (_onStart != null || _onUpdate != null || _onComplete != null || _onKill != null || _onLoop != null || _onRewound != null)
			{
				throw new InvalidOperationException("Attach callbacks to the sequence instead of its children.");
			}

			if (!ReferenceEquals(Manager ?? TweenManager.Default, owner.Manager))
			{
				throw new InvalidOperationException("A sequence and its children must share a TweenManager.");
			}

			Manager = owner.Manager;
			_owner = owner;
			_sequenceOwned = true;
			State = TweenState.Paused;
			// Compaction waits for the next update pass, so building many sequences stays linear.
			Manager.MarkInactive();
		}

		internal bool PrepareFromSequence() => Prepare();

		internal void EvaluateFromSequence(double activeTime)
		{
			double position = Duration == 0f ? 1d : Math.Clamp(activeTime / Duration, 0d, 1d);
			if (CheckTargets() && Sample(position))
			{
				SetProgress(Delay, Math.Clamp(activeTime, 0d, Duration), position == 1d ? 1 : 0, position);
			}
		}

		internal void RestoreFromSequence()
		{
			_busy = true;
			try
			{
				RestoreSequenceBaseline();
			}
			finally
			{
				EndEvaluation();
			}

			if (!EvaluationCancelled && CheckTargets())
			{
				SetProgress(0d, 0d, 0, 0d);
			}
		}

		internal virtual void SetChildCompletion(bool completed)
		{
			State = completed ? TweenState.Completed : TweenState.Paused;
		}

		protected void EnsureCanConfigure()
		{
			EnsureMutable();
			if (_configurationLocked)
			{
				throw new InvalidOperationException("Rewind the tween before changing its configuration.");
			}
		}

		protected abstract void PrepareTween();

		protected abstract void EvaluateTween(float normalizedPosition);

		protected virtual void RestoreSequenceBaseline() => EvaluateTween(0f);

		protected virtual void ReleaseTween() { }

		internal virtual void EvaluatePosition(double position) => EvaluateTween((float)position);

		protected bool CanWriteValue => !EvaluationCancelled && !HasDestroyedTarget();

		private double GetActiveDuration(float duration)
		{
			int loops = TweenTiming.EffectiveLoops(duration, Loops);
			return loops < 0 ? double.PositiveInfinity : (double)duration * loops;
		}

		private void Register(bool play)
		{
			TweenManager manager = Manager ?? TweenManager.Default;
			manager.Register(this, play);
			Manager = manager;
		}

		private void CompleteInternal(bool withCallbacks)
		{
			if (!CheckTargets())
			{
				return;
			}

			int revision = _revision;
			if (!Start(withCallbacks) || revision != _revision)
			{
				return;
			}

			double time = Loops < 0 ? Duration : ActiveDuration;
			double position = TweenTiming.Position(time, Duration, Loops, LoopType);
			CurrentCycle = CycleAt(time, Duration);
			revision = _revision;
			if (Advance(time, position, withCallbacks))
			{
				int previousLoops = LoopsDone;
				SetProgress(Delay, time, TweenTiming.LoopsDone(time, Duration, Loops), position);
				if (withCallbacks)
				{
					NotifyLoops(LoopsDone - previousLoops, revision);
				}

				if (revision != _revision || !CheckTargets())
				{
					return;
				}

				Finish(withCallbacks);
			}
		}

		private bool Start(bool withCallbacks)
		{
			if (!Prepare())
			{
				return false;
			}

			if (!_started)
			{
				_started = true;
				_configurationLocked = true;
				if (withCallbacks)
				{
					Notify(_onStart, Notification.Start);
				}
			}

			return !IsKilled && (_onStart == null || CheckTargets());
		}

		private void Finish(bool withCallbacks)
		{
			State = TweenState.Completed;
			IsBackwards = false;
			Manager?.MarkInactive();
			_revision++;
			// Taken before callbacks: a restart inside OnComplete still resumes those already waiting.
			Action continuations = _continuations;
			_continuations = null;
			if (this is TweenSequence sequence)
			{
				sequence.SetChildrenCompleted(true);
			}

			if (withCallbacks)
			{
				Notify(_onComplete?.GetInvocationList(), Notification.Complete);
			}

			continuations?.Invoke();
		}

		private void KillInternal()
		{
			if (IsKilled)
			{
				return;
			}

			State = TweenState.Killed;
			Manager?.MarkInactive();
			Manager = null;
			_revision++;
			Action[] notification = _onKill;
			Action continuations = _continuations;
			_continuations = null;
			_onStart = _onUpdate = _onKill = _onLoop = _onRewound = null;
			_onComplete = null;
			Target = null;
			_lifetimeTarget = null;

			if (!_busy)
			{
				Cleanup();
			}

			Notify(notification, Notification.Kill);
			continuations?.Invoke();
		}

		private void Cleanup()
		{
			if (!_cleanedUp)
			{
				_cleanedUp = true;
				_owner = null;
				try
				{
					ReleaseTween();
				}
				catch (Exception exception)
				{
					UnityLogger.LogException(exception);
				}
			}
		}

		private bool Prepare()
		{
			if (EvaluationCancelled)
			{
				return false;
			}

			if (!_prepared)
			{
				_busy = true;
				try
				{
					PrepareTween();
					_prepared = !EvaluationCancelled;
				}
				catch
				{
					KillInternal();
					throw;
				}
				finally
				{
					EndEvaluation();
				}
			}

			return !EvaluationCancelled && CheckTargets();
		}

		private void NotifyLoops(int count, int revision)
		{
			for (int loop = 0; loop < count && revision == _revision && _onLoop != null; loop++)
			{
				Notify(_onLoop, Notification.Loop);
			}
		}

		// The cycle being shown; an exact boundary still belongs to the outgoing cycle.
		private int CycleAt(double active, float duration)
		{
			if (LoopType != TweenLoopType.Incremental)
			{
				return 0;
			}

			if (duration == 0f)
			{
				return TweenTiming.EffectiveLoops(duration, Loops) - 1;
			}

			return (int)Math.Clamp(Math.Ceiling(active / duration) - 1d, 0d, int.MaxValue);
		}

		// Sequences override these to run their callbacks in timeline order.
		internal virtual bool Advance(double activeTime, double position, bool withCallbacks) => Sample(position);

		internal virtual void ResetTimelineCursor(double activeTime) { }

		internal virtual bool SupportsIncremental => false;

		// Zero-based cycle of an Incremental tween, zero otherwise.
		internal int CurrentCycle { get; private set; }

		internal int Revision => _revision;

		internal bool Sample(double position)
		{
			if (EvaluationCancelled)
			{
				return false;
			}

			_busy = true;
			try
			{
				EvaluatePosition(position);
			}
			catch
			{
				KillInternal();
				throw;
			}
			finally
			{
				EndEvaluation();
			}

			return !EvaluationCancelled && CheckTargets();
		}

		private void EndEvaluation()
		{
			_busy = false;
			if (IsKilled)
			{
				Cleanup();
			}
		}

		private void SetProgress(double delay, double active, int loopsDone, double position)
		{
			_delayTime = delay;
			_activeTime = active;
			LoopsDone = loopsDone;
			NormalizedPosition = (float)position;
		}

		private TweenCore AttachCallback(ref Action[] field, Action callback)
		{
			EnsureMutable();
			if (callback == null)
			{
				throw new ArgumentNullException(nameof(callback));
			}
			Delegate[] additions = callback.GetInvocationList();
			int length = field?.Length ?? 0;
			Action[] snapshot = new Action[length + additions.Length];
			field?.CopyTo(snapshot, 0);
			additions.CopyTo(snapshot, length);
			field = snapshot;
			return this;
		}

		private void ValidateCallback(Action callback)
		{
			EnsureMutable();
			if (callback == null)
			{
				throw new ArgumentNullException(nameof(callback));
			}
		}

		private void EnsureStandalone()
		{
			if (IsSequenceOwned)
			{
				throw new InvalidOperationException("Control the owning sequence instead of its child tween.");
			}
		}

		private void EnsureMutable()
		{
			EnsureStandalone();
			if (IsKilled)
			{
				throw new InvalidOperationException("The tween has been killed.");
			}

			if (_busy)
			{
				throw new InvalidOperationException("A getter or setter can only stop its tween with Kill().");
			}

			Manager?.EnsureAvailable();
		}

		private static bool IsDestroyed(object target) => target is UnityEngine.Object unityObject && unityObject == null;

		private void Notify(Delegate[] callbacks, Notification notification)
		{
			if (callbacks == null || (_notifications & notification) != 0)
			{
				return;
			}

			_notifications |= notification;
			try
			{
				foreach (Action callback in callbacks)
				{
					if (notification != Notification.Kill && IsKilled)
					{
						break;
					}

					try
					{
						callback();
					}
					catch (Exception exception)
					{
						UnityLogger.LogException(exception);
					}
				}
			}
			finally
			{
				_notifications &= ~notification;
			}
		}
	}
}
