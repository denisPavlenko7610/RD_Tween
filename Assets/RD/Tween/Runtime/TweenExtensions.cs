using UnityEngine;

namespace RD.Tween
{
	public static class TweenExtensions
	{
		public static PropertyTween<Vector3> MoveTo(this Transform transform, Vector3 target, float duration) =>
			MoveTo(transform, target, duration, autoPlay: true);

		public static PropertyTween<Vector3> MoveTo(this Transform transform, Vector3 target, float duration, bool autoPlay)
		{
			TweenArguments.Require(transform);

			return Tween.To(
				transform,
				() => transform.position,
				value => transform.position = value,
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<Vector3> LocalMoveTo(this Transform transform, Vector3 target, float duration) =>
			LocalMoveTo(transform, target, duration, autoPlay: true);

		public static PropertyTween<Vector3> LocalMoveTo(this Transform transform, Vector3 target, float duration, bool autoPlay)
		{
			TweenArguments.Require(transform);

			return Tween.To(
				transform,
				() => transform.localPosition,
				value =>
					transform.localPosition =
						value,
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<Vector3> ScaleTo(this Transform transform, Vector3 target, float duration) =>
			ScaleTo(transform, target, duration, autoPlay: true);

		public static PropertyTween<Vector3> ScaleTo(this Transform transform, Vector3 target, float duration, bool autoPlay)
		{
			TweenArguments.Require(transform);

			return Tween.To(
				transform,
				() => transform.localScale,
				value =>
					transform.localScale =
						value,
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<Quaternion> RotateTo(this Transform transform, Quaternion target, float duration) =>
			RotateTo(transform, target, duration, autoPlay: true);

		public static PropertyTween<Quaternion> RotateTo(this Transform transform, Quaternion target, float duration, bool autoPlay)
		{
			TweenArguments.Require(transform);

			return Tween.To(
				transform,
				() => transform.rotation,
				value =>
					transform.rotation =
						value,
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<Quaternion> RotateTo(
			this Transform transform,
			Vector3 targetEulerAngles,
			float duration
		) =>
			RotateTo(transform, targetEulerAngles, duration, autoPlay: true);

		public static PropertyTween<Quaternion> RotateTo(
			this Transform transform,
			Vector3 targetEulerAngles,
			float duration, bool autoPlay
		)
		{
			TweenArguments.ValidateFinite(targetEulerAngles, nameof(targetEulerAngles));
			return transform.RotateTo(
				Quaternion.Euler(targetEulerAngles),
				duration,
				autoPlay
			);
		}

		public static PropertyTween<Quaternion> LocalRotateTo(
			this Transform transform,
			Quaternion target,
			float duration
		) =>
			LocalRotateTo(transform, target, duration, autoPlay: true);

		public static PropertyTween<Quaternion> LocalRotateTo(
			this Transform transform,
			Quaternion target,
			float duration, bool autoPlay
		)
		{
			TweenArguments.Require(transform);

			return Tween.To(
				transform,
				() => transform.localRotation,
				value =>
					transform.localRotation =
						value,
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<Vector2> AnchoredPositionTo(
			this RectTransform transform,
			Vector2 target,
			float duration
		) =>
			AnchoredPositionTo(transform, target, duration, autoPlay: true);

		public static PropertyTween<Vector2> AnchoredPositionTo(
			this RectTransform transform,
			Vector2 target,
			float duration, bool autoPlay
		)
		{
			TweenArguments.Require(transform);

			return Tween.To(
				transform,
				() => transform.anchoredPosition,
				value =>
					transform.anchoredPosition =
						value,
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<Vector2> SizeDeltaTo(this RectTransform transform, Vector2 target, float duration) =>
			SizeDeltaTo(transform, target, duration, autoPlay: true);

		public static PropertyTween<Vector2> SizeDeltaTo(this RectTransform transform, Vector2 target, float duration, bool autoPlay)
		{
			TweenArguments.Require(transform);

			return Tween.To(
				transform,
				() => transform.sizeDelta,
				value =>
					transform.sizeDelta =
						value,
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<float> FadeTo(this CanvasGroup canvasGroup, float target, float duration) =>
			FadeTo(canvasGroup, target, duration, autoPlay: true);

		public static PropertyTween<float> FadeTo(this CanvasGroup canvasGroup, float target, float duration, bool autoPlay)
		{
			TweenArguments.Require(canvasGroup);

			return Tween.To(
				canvasGroup,
				() => canvasGroup.alpha,
				value =>
					canvasGroup.alpha =
						value,
				target,
				duration,
				autoPlay
			);
		}



		public static PropertyTween<Color> ColorTo(this SpriteRenderer renderer, Color target, float duration) =>
			ColorTo(renderer, target, duration, autoPlay: true);

		public static PropertyTween<Color> ColorTo(this SpriteRenderer renderer, Color target, float duration, bool autoPlay)
		{
			TweenArguments.Require(renderer);

			return Tween.To(
				renderer,
				() => renderer.color,
				value =>
					renderer.color =
						value,
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<float> FadeTo(this SpriteRenderer renderer, float target, float duration) =>
			FadeTo(renderer, target, duration, autoPlay: true);

		public static PropertyTween<float> FadeTo(this SpriteRenderer renderer, float target, float duration, bool autoPlay)
		{
			TweenArguments.Require(renderer);

			return Tween.To(
				renderer,
				() => renderer.color.a,
				value =>
				{
					Color color =
						renderer.color;

					color.a =
						value;

					renderer.color =
						color;
				},
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<Color> BackgroundColorTo(this Camera camera, Color target, float duration) =>
			BackgroundColorTo(camera, target, duration, autoPlay: true);

		public static PropertyTween<Color> BackgroundColorTo(this Camera camera, Color target, float duration, bool autoPlay)
		{
			TweenArguments.Require(camera);

			return Tween.To(
				camera,
				() => camera.backgroundColor,
				value =>
					camera.backgroundColor =
						value,
				target,
				duration,
				autoPlay
			);
		}
	}
}
