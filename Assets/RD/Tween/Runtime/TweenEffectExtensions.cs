using UnityEngine;

namespace RD.Tween
{
	public static class TweenEffectExtensions
	{
		public static TweenCore JumpTo(this Transform transform, Vector3 target, float duration, float height) =>
			JumpTo(transform, target, duration, height, autoPlay: true);

		public static TweenCore JumpTo(this Transform transform, Vector3 target, float duration, float height, bool autoPlay)
		{
			TweenArguments.Require(transform);

			return Start(new JumpTween(transform, target, duration, height, local: false), autoPlay);
		}

		public static TweenCore LocalJumpTo(this Transform transform, Vector3 target, float duration, float height) =>
			LocalJumpTo(transform, target, duration, height, autoPlay: true);

		public static TweenCore LocalJumpTo(this Transform transform, Vector3 target, float duration, float height, bool autoPlay)
		{
			TweenArguments.Require(transform);

			return Start(new JumpTween(transform, target, duration, height, local: true), autoPlay);
		}

		public static TweenCore PunchPosition(
			this Transform transform,
			Vector3 punch,
			float duration,
			int vibrato = 8,
			float elasticity = 1f
		) =>
			PunchPosition(transform, punch, duration, autoPlay: true, vibrato: vibrato, elasticity: elasticity);

		public static TweenCore PunchPosition(
			this Transform transform,
			Vector3 punch,
			float duration,
			bool autoPlay,
			int vibrato = 8,
			float elasticity = 1f
		)
		{
			TweenArguments.Require(transform);

			return Start(
				new PunchVector3Tween(
					transform,
					() => transform.position,
					value => transform.position = value,
					punch,
					duration,
					vibrato,
					elasticity
				),
				autoPlay
			);
		}

		public static TweenCore PunchLocalPosition(
			this Transform transform,
			Vector3 punch,
			float duration,
			int vibrato = 8,
			float elasticity = 1f
		) =>
			PunchLocalPosition(transform, punch, duration, autoPlay: true, vibrato: vibrato, elasticity: elasticity);

		public static TweenCore PunchLocalPosition(
			this Transform transform,
			Vector3 punch,
			float duration,
			bool autoPlay,
			int vibrato = 8,
			float elasticity = 1f
		)
		{
			TweenArguments.Require(transform);

			return Start(
				new PunchVector3Tween(
					transform,
					() => transform.localPosition,
					value => transform.localPosition = value,
					punch,
					duration,
					vibrato,
					elasticity
				),
				autoPlay
			);
		}

		public static TweenCore PunchScale(
			this Transform transform,
			Vector3 punch,
			float duration,
			int vibrato = 8,
			float elasticity = 1f
		) =>
			PunchScale(transform, punch, duration, autoPlay: true, vibrato: vibrato, elasticity: elasticity);

		public static TweenCore PunchScale(
			this Transform transform,
			Vector3 punch,
			float duration,
			bool autoPlay,
			int vibrato = 8,
			float elasticity = 1f
		)
		{
			TweenArguments.Require(transform);

			return Start(
				new PunchVector3Tween(
					transform,
					() => transform.localScale,
					value => transform.localScale = value,
					punch,
					duration,
					vibrato,
					elasticity
				),
				autoPlay
			);
		}

		public static TweenCore PunchRotation(
			this Transform transform,
			Vector3 punchEuler,
			float duration,
			int vibrato = 8,
			float elasticity = 1f
		) =>
			PunchRotation(transform, punchEuler, duration, autoPlay: true, vibrato: vibrato, elasticity: elasticity);

		public static TweenCore PunchRotation(
			this Transform transform,
			Vector3 punchEuler,
			float duration,
			bool autoPlay,
			int vibrato = 8,
			float elasticity = 1f
		)
		{
			TweenArguments.Require(transform);

			return Start(new PunchRotationTween(transform, punchEuler, duration, vibrato, elasticity), autoPlay);
		}

		public static TweenCore ShakePosition(
			this Transform transform,
			Vector3 strength,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		) =>
			ShakePosition(transform, strength, duration, autoPlay: true, vibrato: vibrato, randomness: randomness, seed: seed);

		public static TweenCore ShakePosition(
			this Transform transform,
			Vector3 strength,
			float duration,
			bool autoPlay,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		)
		{
			TweenArguments.Require(transform);

			return Start(
				new ShakeVector3Tween(
					transform,
					() => transform.position,
					value => transform.position = value,
					strength,
					duration,
					vibrato,
					randomness,
					seed
				),
				autoPlay
			);
		}

		public static TweenCore ShakePosition(
			this Transform transform,
			float strength,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		) =>
			ShakePosition(transform, strength, duration, autoPlay: true, vibrato: vibrato, randomness: randomness, seed: seed);

		public static TweenCore ShakePosition(
			this Transform transform,
			float strength,
			float duration,
			bool autoPlay,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		)
		{
			return transform.ShakePosition(Vector3.one * strength, duration, autoPlay, vibrato, randomness, seed);
		}

		public static TweenCore ShakeLocalPosition(
			this Transform transform,
			Vector3 strength,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		) =>
			ShakeLocalPosition(transform, strength, duration, autoPlay: true, vibrato: vibrato, randomness: randomness, seed: seed);

		public static TweenCore ShakeLocalPosition(
			this Transform transform,
			Vector3 strength,
			float duration,
			bool autoPlay,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		)
		{
			TweenArguments.Require(transform);

			return Start(
				new ShakeVector3Tween(
					transform,
					() => transform.localPosition,
					value => transform.localPosition = value,
					strength,
					duration,
					vibrato,
					randomness,
					seed
				),
				autoPlay
			);
		}

		public static TweenCore ShakeScale(
			this Transform transform,
			Vector3 strength,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		) =>
			ShakeScale(transform, strength, duration, autoPlay: true, vibrato: vibrato, randomness: randomness, seed: seed);

		public static TweenCore ShakeScale(
			this Transform transform,
			Vector3 strength,
			float duration,
			bool autoPlay,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		)
		{
			TweenArguments.Require(transform);

			return Start(
				new ShakeVector3Tween(
					transform,
					() => transform.localScale,
					value => transform.localScale = value,
					strength,
					duration,
					vibrato,
					randomness,
					seed
				),
				autoPlay
			);
		}

		public static TweenCore ShakeRotation(
			this Transform transform,
			Vector3 strengthEuler,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		) =>
			ShakeRotation(transform, strengthEuler, duration, autoPlay: true, vibrato: vibrato, randomness: randomness, seed: seed);

		public static TweenCore ShakeRotation(
			this Transform transform,
			Vector3 strengthEuler,
			float duration,
			bool autoPlay,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		)
		{
			TweenArguments.Require(transform);

			return Start(new ShakeRotationTween(transform, strengthEuler, duration, vibrato, randomness, seed), autoPlay);
		}

		private static TweenCore Start(TweenCore tween, bool autoPlay)
		{
			tween.Manager = TweenManager.Default;
			if (autoPlay)
			{
				tween.Play();
			}

			return tween;
		}
	}
}
