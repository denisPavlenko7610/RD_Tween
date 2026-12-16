using System;
using UnityEngine;

namespace RD.Tween.Examples
{
	public sealed class HudPulseService
	{
		private readonly TweenManager _tweens;

		public HudPulseService(TweenManager tweens)
		{
			_tweens = tweens ?? throw new ArgumentNullException(nameof(tweens));
		}

		public TweenCore PulseScale(Transform target, float peakScale = 1.15f, float duration = 0.18f)
		{
			if (target == null)
			{
				throw new ArgumentNullException(nameof(target));
			}

			Vector3 originalScale = default;
			return _tweens.To(
					target,
					() =>
					{
						originalScale = target.localScale;
						return 1f;
					},
					value => target.localScale = originalScale * value,
					peakScale,
					duration)
				.SetLoops(2, TweenLoopType.Yoyo);
		}
	}
}
