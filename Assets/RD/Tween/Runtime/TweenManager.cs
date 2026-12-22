using System;
using System.Collections.Generic;
using UnityEngine;
using RDTween.Internal;

namespace RDTween
{
	internal sealed partial class TweenManager : IDisposable
	{
		private const string RunnerName = "[RD.Tween]";
		private static TweenManager _default;
		private static bool _shuttingDown;

		private readonly List<TweenCore> _active = new();
		private TweenRunner _runner;
		private int _iterationDepth;
		private long _updatePass;
		private bool _updating;
		private bool _disposed;
		private bool _needsCompaction;

		public bool IsDisposed => _disposed;

		internal static TweenManager Current => !_shuttingDown && _default is { IsDisposed: false } ? _default : null;

		internal static TweenManager Default
		{
			get
			{
				ThrowIfShuttingDown();
				return _default ??= new TweenManager();
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			_shuttingDown = true;
			_default?.Dispose();
			_default = null;
			_shuttingDown = false;
			Application.quitting -= BeginShutdown;
			Application.quitting += BeginShutdown;
		}

		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		private static void RegisterEditorLifecycle()
		{
			UnityEditor.EditorApplication.playModeStateChanged += HandlePlayModeChange;
		}

		private static void HandlePlayModeChange(UnityEditor.PlayModeStateChange change)
		{
			if (change == UnityEditor.PlayModeStateChange.ExitingPlayMode)
			{
				BeginShutdown();
			}
			else if (change == UnityEditor.PlayModeStateChange.EnteredEditMode)
			{
				_default?.Dispose();
				_default = null;
				_shuttingDown = false;
			}
		}
		#endif

		internal static void BeginShutdown()
		{
			_shuttingDown = true;
		}

		internal void EnsureAvailable()
		{
			if (_disposed)
			{
				throw new ObjectDisposedException(nameof(TweenManager));
			}

			ThrowIfShuttingDown();
		}

		private static void ThrowIfShuttingDown()
		{
			if (_shuttingDown)
			{
				throw new InvalidOperationException("Tween playback is unavailable during application shutdown.");
			}
		}

		public PropertyTween<float> To(
			object target,
			Func<float> getter,
			Action<float> setter,
			float endValue,
			float duration
		)
		{
			return Register(new PropertyTween<float>(target, getter, setter, endValue, duration, TweenValues.Float));
		}

		public PropertyTween<int> To(
			object target,
			Func<int> getter,
			Action<int> setter,
			int endValue,
			float duration
		)
		{
			return Register(new PropertyTween<int>(target, getter, setter, endValue, duration, TweenValues.Int));
		}

		public PropertyTween<Vector2> To(
			object target,
			Func<Vector2> getter,
			Action<Vector2> setter,
			Vector2 endValue,
			float duration
		)
		{
			return Register(new PropertyTween<Vector2>(target, getter, setter, endValue, duration, TweenValues.Vector2));
		}

		public PropertyTween<Vector3> To(
			object target,
			Func<Vector3> getter,
			Action<Vector3> setter,
			Vector3 endValue,
			float duration
		)
		{
			return Register(new PropertyTween<Vector3>(target, getter, setter, endValue, duration, TweenValues.Vector3));
		}

		public PropertyTween<Color> To(
			object target,
			Func<Color> getter,
			Action<Color> setter,
			Color endValue,
			float duration
		)
		{
			return Register(new PropertyTween<Color>(target, getter, setter, endValue, duration, TweenValues.Color));
		}

		public PropertyTween<Quaternion> To(
			object target,
			Func<Quaternion> getter,
			Action<Quaternion> setter,
			Quaternion endValue,
			float duration
		)
		{
			return Register(new PropertyTween<Quaternion>(target, getter, setter, endValue, duration, TweenValues.Quaternion));
		}

		public TweenSequence Sequence()
		{
			EnsureAvailable();
			TweenSequence sequence = new TweenSequence();

			sequence.Manager = this;
			sequence.AutoPlay();

			return sequence;
		}

		public TweenCore DelayedCall(float delay, Action callback)
		{
			EnsureAvailable();
			if (callback == null)
			{
				throw new ArgumentNullException(nameof(callback));
			}

			if (float.IsNaN(delay) || float.IsInfinity(delay) || delay < 0f)
			{
				throw new ArgumentOutOfRangeException(nameof(delay));
			}

			DelayTween tween = new DelayTween();

			tween.Manager = this;

			tween
				.SetDelay(delay)
				.OnComplete(callback)
				.Play();

			return tween;
		}

		public int Kill(object target, bool complete = false) => Group(GroupAction.Kill, target, option: complete);

		public int KillAll(bool complete = false) => Group(GroupAction.Kill, null, all: true, option: complete);

		public int Pause(object target) => Group(GroupAction.Pause, target);

		public int PauseAll() => Group(GroupAction.Pause, null, all: true);

		public int Resume(object target) => Group(GroupAction.Resume, target);

		public int ResumeAll() => Group(GroupAction.Resume, null, all: true);

		public int Complete(object target, bool withCallbacks = true) => Group(
			GroupAction.Complete,
			target,
			option: withCallbacks
		);

		public bool IsTweening(object target) => Group(GroupAction.Find, target) != 0;

		public int ActiveCount() => Group(GroupAction.Count, null, all: true);

		public void Dispose()
		{
			if (_disposed)
			{
				return;
			}

			_disposed = true;
			TweenRunner runner = _runner;
			_runner = null;
			if (runner != null)
			{
				runner.enabled = false;
				UnityEngine.Object.Destroy(runner.gameObject);
			}

			_iterationDepth++;
			try
			{
				for (int index = _active.Count - 1; index >= 0; index--)
				{
					TweenCore tween = _active[index];
					if (!tween.IsSequenceOwned && (!tween.IsComplete || tween.IsEvaluating))
					{
						tween.KillFromManager();
					}
				}
			}
			finally
			{
				_needsCompaction = true;
				EndIteration();
			}
		}

		internal void Register(TweenCore tween, bool play)
		{
			EnsureAvailable();
			if (play || Application.isPlaying)
			{
				EnsureRunner();
			}

			if (!tween.IsRegistered)
			{
				_active.Add(tween);
				tween.IsRegistered = true;
			}

			if (_updating)
			{
				tween.RegistrationPass = _updatePass;
			}
		}

		internal void MarkInactive()
		{
			_needsCompaction = true;
		}

		internal void Update(TweenUpdateType updateType, float scaledDeltaTime, float unscaledDeltaTime)
		{
			if (_disposed || _shuttingDown || _updating)
			{
				return;
			}

			int frame = Time.frameCount;
			_updatePass++;
			_updating = true;
			_iterationDepth++;
			try
			{
				for (int index = _active.Count - 1; index >= 0 && !_disposed; index--)
				{
					TweenCore tween = _active[index];
					if (!tween.IsActive || tween.IsSequenceOwned || tween.RegistrationPass == _updatePass)
					{
						continue;
					}

					try
					{
						if (updateType == TweenUpdateType.Normal && tween.UpdateType == TweenUpdateType.Fixed)
						{
							tween.CheckTargets();
						}
						else if (tween.UpdateType == updateType && tween.UpdateChangeFrame != frame)
						{
							tween.Tick(tween.IsUnscaledTime ? unscaledDeltaTime : scaledDeltaTime);
						}
					}
					catch (Exception exception)
					{
						tween.KillFromManager();
						UnityLogger.LogException(exception);
					}
				}
			}
			finally
			{
				_updating = false;
				EndIteration();
			}
		}

		internal void HandleRunnerDestroyed(TweenRunner runner)
		{
			if (!ReferenceEquals(_runner, runner))
			{
				return;
			}

			GameObject runnerObject = runner.gameObject;
			_runner = null;
			Dispose();
			if (runnerObject != null && Application.isPlaying && !_shuttingDown)
			{
				UnityEngine.Object.Destroy(runnerObject);
			}

			if (ReferenceEquals(_default, this) && !_shuttingDown)
			{
				_default = null;
			}
		}

		internal PropertyTween<T> To<T>(
			object state,
			Func<object, T> read,
			Action<object, T> write,
			T endValue,
			float duration,
			TweenValue<T> value
		) =>
			Register(new PropertyTween<T>(state, read, write, endValue, duration, value));

		private PropertyTween<T> Register<T>(PropertyTween<T> tween)
		{
			EnsureAvailable();
			tween.Manager = this;
			tween.AutoPlay();
			return tween;
		}

		private enum GroupAction
		{
			Kill,
			Pause,
			Resume,
			Complete,
			Find,
			Count
		}

		private int Group(GroupAction action, object key, bool all = false, bool option = false)
		{
			if (action is GroupAction.Find or GroupAction.Count)
			{
				if (_disposed || _shuttingDown)
				{
					return 0;
				}
			}
			else
			{
				EnsureAvailable();
			}

			if (!all && key == null)
			{
				return 0;
			}

			_iterationDepth++;
			try
			{
				int count = 0;
				int limit = _active.Count;
				for (int offset = 0; offset < limit && !_disposed; offset++)
				{
					int index = action == GroupAction.Kill ? limit - 1 - offset : offset;
					TweenCore tween = _active[index];
					if (!tween.IsActive
						|| tween.IsSequenceOwned
						|| (!all && !ReferenceEquals(tween.Target, key))
						|| !tween.IsActive
						|| _disposed)
					{
						continue;
					}

					switch (action)
					{
						case GroupAction.Kill:
							tween.Kill(option);
							break;

						case GroupAction.Pause:
							if (!tween.IsPlaying)
							{
								continue;
							}

							tween.Pause();
							break;

						case GroupAction.Resume:
							if (!tween.IsPaused)
							{
								continue;
							}

							tween.Resume();
							break;

						case GroupAction.Complete:
							tween.Complete(option);
							break;

						case GroupAction.Find:
							return 1;
					}

					count++;
				}

				return count;
			}
			finally
			{
				EndIteration();
			}
		}

		private void EndIteration()
		{
			if (--_iterationDepth != 0 || !_needsCompaction)
			{
				return;
			}

			_needsCompaction = false;
			int kept = 0;
			for (int index = 0; index < _active.Count; index++)
			{
				TweenCore tween = _active[index];
				if (!_disposed && !tween.IsSequenceOwned && (tween.IsActive || tween.IsEvaluating))
				{
					_active[kept++] = tween;
				}
				else
				{
					tween.IsRegistered = false;
				}
			}

			_active.RemoveRange(kept, _active.Count - kept);
			if (_disposed)
			{
				_active.Capacity = 0;
			}
		}

		private void EnsureRunner()
		{
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException("Tweens can only run while the application is playing.");
			}

			if (!ReferenceEquals(_runner, null))
			{
				if (_runner == null)
				{
					throw new InvalidOperationException("The tween runner is being destroyed.");
				}

				return;
			}

			GameObject gameObject = new GameObject(RunnerName);
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			_runner = gameObject.AddComponent<TweenRunner>();
			_runner.Initialize(this);
		}
	}
}