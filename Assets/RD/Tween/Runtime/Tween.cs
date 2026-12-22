using System;
using UnityEngine;

namespace RDTween
{
	public static class Tween
	{
		public static PropertyTween<float> To(
			object target,
			Func<float> getter,
			Action<float> setter,
			float endValue,
			float duration
		)
		{
			return TweenManager.Default.To(
				target,
				getter,
				setter,
				endValue,
				duration
			);
		}

		public static PropertyTween<int> To(
			object target,
			Func<int> getter,
			Action<int> setter,
			int endValue,
			float duration
		)
		{
			return TweenManager.Default.To(
				target,
				getter,
				setter,
				endValue,
				duration
			);
		}

		public static PropertyTween<Vector2> To(
			object target,
			Func<Vector2> getter,
			Action<Vector2> setter,
			Vector2 endValue,
			float duration
		)
		{
			return TweenManager.Default.To(
				target,
				getter,
				setter,
				endValue,
				duration
			);
		}

		public static PropertyTween<Vector3> To(
			object target,
			Func<Vector3> getter,
			Action<Vector3> setter,
			Vector3 endValue,
			float duration
		)
		{
			return TweenManager.Default.To(
				target,
				getter,
				setter,
				endValue,
				duration
			);
		}

		public static PropertyTween<Color> To(
			object target,
			Func<Color> getter,
			Action<Color> setter,
			Color endValue,
			float duration
		)
		{
			return TweenManager.Default.To(
				target,
				getter,
				setter,
				endValue,
				duration
			);
		}

		public static PropertyTween<Quaternion> To(
			object target,
			Func<Quaternion> getter,
			Action<Quaternion> setter,
			Quaternion endValue,
			float duration
		)
		{
			return TweenManager.Default.To(
				target,
				getter,
				setter,
				endValue,
				duration
			);
		}

		public static TweenSequence Sequence()
		{
			return TweenManager.Default.Sequence();
		}

		public static TweenCore DelayedCall(
			float delay,
			Action callback
		)
		{
			return TweenManager.Default.DelayedCall(delay, callback);
		}

		public static int Kill(object target, bool complete = false) => TweenManager.Current?.Kill(target, complete) ?? 0;

		public static int Pause(object target) => TweenManager.Current?.Pause(target) ?? 0;

		public static int Resume(object target) => TweenManager.Current?.Resume(target) ?? 0;

		public static int Complete(object target, bool withCallbacks = true) =>
			TweenManager.Current?.Complete(target, withCallbacks) ?? 0;

		public static int KillAll(bool complete = false) => TweenManager.Current?.KillAll(complete) ?? 0;

		public static int PauseAll() => TweenManager.Current?.PauseAll() ?? 0;

		public static int ResumeAll() => TweenManager.Current?.ResumeAll() ?? 0;

		public static bool IsTweening(object target) => TweenManager.Current?.IsTweening(target) ?? false;

		public static int ActiveCount() => TweenManager.Current?.ActiveCount() ?? 0;
	}
}
