#if RD_TWEEN_UIELEMENTS
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace RDTween
{
	// A VisualElement is not destroyed like a GameObject: call Tween.Kill(element) when its view goes away.
	public static class TweenUIToolkitExtensions
	{
		public static PropertyTween<float> FadeTo(this VisualElement element, float target, float duration) =>
			Create(
				element,
				static state =>
				{
					VisualElement e = (VisualElement)state;
					return e.style.opacity.keyword == StyleKeyword.Undefined ? e.style.opacity.value : e.resolvedStyle.opacity;
				},
				static (state, value) => ((VisualElement)state).style.opacity = value,
				target,
				duration,
				TweenValues.Float
			);

		// Pixels.
		public static PropertyTween<Vector2> TranslateTo(this VisualElement element, Vector2 target, float duration) =>
			Create(
				element,
				static state =>
				{
					VisualElement e = (VisualElement)state;
					if (e.style.translate.keyword != StyleKeyword.Undefined)
					{
						return (Vector2)e.resolvedStyle.translate;
					}

					Translate translate = e.style.translate.value;
					return new Vector2(translate.x.value, translate.y.value);
				},
				static (state, value) => ((VisualElement)state).style.translate = new Translate(value.x, value.y),
				target,
				duration,
				TweenValues.Vector2
			);

		public static PropertyTween<Vector2> ScaleTo(this VisualElement element, Vector2 target, float duration) =>
			Create(
				element,
				static state =>
				{
					VisualElement e = (VisualElement)state;
					Vector3 scale = e.style.scale.keyword == StyleKeyword.Undefined
						? e.style.scale.value.value
						: e.resolvedStyle.scale.value;
					return (Vector2)scale;
				},
				static (state, value) => ((VisualElement)state).style.scale = new Scale(value),
				target,
				duration,
				TweenValues.Vector2
			);

		public static PropertyTween<Vector2> ScaleTo(this VisualElement element, float target, float duration) =>
			element.ScaleTo(new Vector2(target, target), duration);

		// Degrees, keeping full turns.
		public static PropertyTween<float> RotateTo(this VisualElement element, float degrees, float duration) =>
			Create(
				element,
				static state =>
				{
					VisualElement e = (VisualElement)state;
					Angle angle = e.style.rotate.keyword == StyleKeyword.Undefined
						? e.style.rotate.value.angle
						: e.resolvedStyle.rotate.angle;
					return angle.ToDegrees();
				},
				static (state, value) => ((VisualElement)state).style.rotate = new Rotate(Angle.Degrees(value)),
				degrees,
				duration,
				TweenValues.Float
			);

		public static PropertyTween<Color> ColorTo(this VisualElement element, Color target, float duration) =>
			Create(
				element,
				static state =>
				{
					VisualElement e = (VisualElement)state;
					return e.style.color.keyword == StyleKeyword.Undefined ? e.style.color.value : e.resolvedStyle.color;
				},
				static (state, value) => ((VisualElement)state).style.color = value,
				target,
				duration,
				TweenValues.Color
			);

		public static PropertyTween<Color> BackgroundColorTo(this VisualElement element, Color target, float duration) =>
			Create(
				element,
				static state =>
				{
					VisualElement e = (VisualElement)state;
					return e.style.backgroundColor.keyword == StyleKeyword.Undefined
						? e.style.backgroundColor.value
						: e.resolvedStyle.backgroundColor;
				},
				static (state, value) => ((VisualElement)state).style.backgroundColor = value,
				target,
				duration,
				TweenValues.Color
			);

		private static PropertyTween<T> Create<T>(
			VisualElement element,
			Func<object, T> read,
			Action<object, T> write,
			T target,
			float duration,
			TweenValue<T> value
		)
		{
			if (element == null)
			{
				throw new ArgumentNullException(nameof(element));
			}

			return TweenManager.Default.To(element, read, write, target, duration, value);
		}
	}
}
#endif
