using UnityEngine;

namespace RDTween
{
	public static class TweenExtensions
	{
		public static PropertyTween<Vector3> MoveTo(this Transform transform, Vector3 target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).position,
				static (state, value) => ((Transform)state).position = value,
				target,
				duration,
				TweenValues.Vector3
			);
		}

		public static PropertyTween<Vector3> LocalMoveTo(this Transform transform, Vector3 target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).localPosition,
				static (state, value) => ((Transform)state).localPosition = value,
				target,
				duration,
				TweenValues.Vector3
			);
		}

		public static PropertyTween<Vector3> ScaleTo(this Transform transform, Vector3 target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).localScale,
				static (state, value) => ((Transform)state).localScale = value,
				target,
				duration,
				TweenValues.Vector3
			);
		}

		public static PropertyTween<Quaternion> RotateTo(this Transform transform, Quaternion target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).rotation,
				static (state, value) => ((Transform)state).rotation = value,
				target,
				duration,
				TweenValues.Quaternion
			);
		}

		public static PropertyTween<Quaternion> RotateTo(this Transform transform, Vector3 targetEulerAngles, float duration)
		{
			TweenArguments.ValidateFinite(targetEulerAngles, nameof(targetEulerAngles));
			return transform.RotateTo(Quaternion.Euler(targetEulerAngles), duration);
		}

		public static PropertyTween<Quaternion> LocalRotateTo(this Transform transform, Quaternion target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).localRotation,
				static (state, value) => ((Transform)state).localRotation = value,
				target,
				duration,
				TweenValues.Quaternion
			);
		}

		public static PropertyTween<Vector2> AnchoredPositionTo(this RectTransform transform, Vector2 target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((RectTransform)state).anchoredPosition,
				static (state, value) => ((RectTransform)state).anchoredPosition = value,
				target,
				duration,
				TweenValues.Vector2
			);
		}

		public static PropertyTween<Vector2> SizeDeltaTo(this RectTransform transform, Vector2 target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((RectTransform)state).sizeDelta,
				static (state, value) => ((RectTransform)state).sizeDelta = value,
				target,
				duration,
				TweenValues.Vector2
			);
		}

		public static PropertyTween<float> FadeTo(this CanvasGroup canvasGroup, float target, float duration)
		{
			TweenArguments.Require(canvasGroup);

			return TweenManager.Default.To(
				canvasGroup,
				static state => ((CanvasGroup)state).alpha,
				static (state, value) => ((CanvasGroup)state).alpha = value,
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<Color> ColorTo(this SpriteRenderer renderer, Color target, float duration)
		{
			TweenArguments.Require(renderer);

			return TweenManager.Default.To(
				renderer,
				static state => ((SpriteRenderer)state).color,
				static (state, value) => ((SpriteRenderer)state).color = value,
				target,
				duration,
				TweenValues.Color
			);
		}

		public static PropertyTween<float> FadeTo(this SpriteRenderer renderer, float target, float duration)
		{
			TweenArguments.Require(renderer);

			return TweenManager.Default.To(
				renderer,
				static state => ((SpriteRenderer)state).color.a,
				static (state, value) => SetAlpha((SpriteRenderer)state, value),
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<Color> BackgroundColorTo(this Camera camera, Color target, float duration)
		{
			TweenArguments.Require(camera);

			return TweenManager.Default.To(
				camera,
				static state => ((Camera)state).backgroundColor,
				static (state, value) => ((Camera)state).backgroundColor = value,
				target,
				duration,
				TweenValues.Color
			);
		}

		public static PropertyTween<float> MoveXTo(this Transform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).position.x,
				static (state, value) =>
				{
					Vector3 vector = ((Transform)state).position;
					vector.x = value;
					((Transform)state).position = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> LocalMoveXTo(this Transform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).localPosition.x,
				static (state, value) =>
				{
					Vector3 vector = ((Transform)state).localPosition;
					vector.x = value;
					((Transform)state).localPosition = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> ScaleXTo(this Transform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).localScale.x,
				static (state, value) =>
				{
					Vector3 vector = ((Transform)state).localScale;
					vector.x = value;
					((Transform)state).localScale = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> MoveYTo(this Transform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).position.y,
				static (state, value) =>
				{
					Vector3 vector = ((Transform)state).position;
					vector.y = value;
					((Transform)state).position = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> LocalMoveYTo(this Transform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).localPosition.y,
				static (state, value) =>
				{
					Vector3 vector = ((Transform)state).localPosition;
					vector.y = value;
					((Transform)state).localPosition = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> ScaleYTo(this Transform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).localScale.y,
				static (state, value) =>
				{
					Vector3 vector = ((Transform)state).localScale;
					vector.y = value;
					((Transform)state).localScale = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> MoveZTo(this Transform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).position.z,
				static (state, value) =>
				{
					Vector3 vector = ((Transform)state).position;
					vector.z = value;
					((Transform)state).position = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> LocalMoveZTo(this Transform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).localPosition.z,
				static (state, value) =>
				{
					Vector3 vector = ((Transform)state).localPosition;
					vector.z = value;
					((Transform)state).localPosition = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> ScaleZTo(this Transform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((Transform)state).localScale.z,
				static (state, value) =>
				{
					Vector3 vector = ((Transform)state).localScale;
					vector.z = value;
					((Transform)state).localScale = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> AnchoredPositionXTo(this RectTransform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((RectTransform)state).anchoredPosition.x,
				static (state, value) =>
				{
					Vector2 vector = ((RectTransform)state).anchoredPosition;
					vector.x = value;
					((RectTransform)state).anchoredPosition = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> AnchoredPositionYTo(this RectTransform transform, float target, float duration)
		{
			TweenArguments.Require(transform);

			return TweenManager.Default.To(
				transform,
				static state => ((RectTransform)state).anchoredPosition.y,
				static (state, value) =>
				{
					Vector2 vector = ((RectTransform)state).anchoredPosition;
					vector.y = value;
					((RectTransform)state).anchoredPosition = vector;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<Vector3> ScaleTo(this Transform transform, float target, float duration) =>
			transform.ScaleTo(new Vector3(target, target, target), duration);

		// Turns by the given Euler angles, keeping every revolution: 720 spins twice.
		public static PropertyTween<Vector3> RotateBy(this Transform transform, Vector3 eulerAngles, float duration)
		{
			TweenArguments.Require(transform);

			PropertyTween<Vector3> tween = TweenManager.Default.To(
				new Rotation(transform),
				static state =>
				{
					Rotation rotation = (Rotation)state;
					rotation.Start = rotation.Transform.rotation;
					return Vector3.zero;
				},
				static (state, value) =>
				{
					Rotation rotation = (Rotation)state;
					rotation.Transform.rotation = Quaternion.Euler(value) * rotation.Start;
				},
				eulerAngles,
				duration,
				TweenValues.Vector3
			);
			tween.Own(transform);
			return tween;
		}

		// Turns by the given Euler angles, keeping every revolution: 720 spins twice.
		public static PropertyTween<Vector3> LocalRotateBy(this Transform transform, Vector3 eulerAngles, float duration)
		{
			TweenArguments.Require(transform);

			PropertyTween<Vector3> tween = TweenManager.Default.To(
				new Rotation(transform),
				static state =>
				{
					Rotation rotation = (Rotation)state;
					rotation.Start = rotation.Transform.localRotation;
					return Vector3.zero;
				},
				static (state, value) =>
				{
					Rotation rotation = (Rotation)state;
					rotation.Transform.localRotation = rotation.Start * Quaternion.Euler(value);
				},
				eulerAngles,
				duration,
				TweenValues.Vector3
			);
			tween.Own(transform);
			return tween;
		}

		private sealed class Rotation
		{
			public readonly Transform Transform;
			public Quaternion Start;

			public Rotation(Transform transform) => Transform = transform;
		}

		private static void SetAlpha(SpriteRenderer renderer, float alpha)
		{
			Color color = renderer.color;
			color.a = alpha;
			renderer.color = color;
		}
	}
}
