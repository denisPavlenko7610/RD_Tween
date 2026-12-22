using UnityEngine;
using UnityEngine.UI;

namespace RDTween
{
	public static class TweenUGUIExtensions
	{
		public static PropertyTween<Color> ColorTo(this Graphic graphic, Color target, float duration)
		{
			TweenArguments.Require(graphic);

			return TweenManager.Default.To(
				graphic,
				static state => ((Graphic)state).color,
				static (state, value) => ((Graphic)state).color = value,
				target,
				duration,
				TweenValues.Color
			);
		}

		public static PropertyTween<float> FadeTo(this Graphic graphic, float target, float duration)
		{
			TweenArguments.Require(graphic);

			return TweenManager.Default.To(
				graphic,
				static state => ((Graphic)state).color.a,
				static (state, value) => SetAlpha((Graphic)state, value),
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> FillAmountTo(this Image image, float target, float duration)
		{
			TweenArguments.Require(image);

			return TweenManager.Default.To(
				image,
				static state => ((Image)state).fillAmount,
				static (state, value) => ((Image)state).fillAmount = value,
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> ValueTo(this Slider slider, float target, float duration)
		{
			TweenArguments.Require(slider);

			return TweenManager.Default.To(
				slider,
				static state => ((Slider)state).value,
				static (state, value) => ((Slider)state).value = value,
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<Vector2> ScrollTo(this ScrollRect scroll, Vector2 target, float duration)
		{
			TweenArguments.Require(scroll);

			return TweenManager.Default.To(
				scroll,
				static state => ((ScrollRect)state).normalizedPosition,
				static (state, value) => ((ScrollRect)state).normalizedPosition = value,
				target,
				duration,
				TweenValues.Vector2
			);
		}

		public static PropertyTween<float> ScrollHorizontalTo(this ScrollRect scroll, float target, float duration)
		{
			TweenArguments.Require(scroll);

			return TweenManager.Default.To(
				scroll,
				static state => ((ScrollRect)state).horizontalNormalizedPosition,
				static (state, value) => ((ScrollRect)state).horizontalNormalizedPosition = value,
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> ScrollVerticalTo(this ScrollRect scroll, float target, float duration)
		{
			TweenArguments.Require(scroll);

			return TweenManager.Default.To(
				scroll,
				static state => ((ScrollRect)state).verticalNormalizedPosition,
				static (state, value) => ((ScrollRect)state).verticalNormalizedPosition = value,
				target,
				duration,
				TweenValues.Float
			);
		}

		private static void SetAlpha(Graphic renderer, float alpha)
		{
			Color color = renderer.color;
			color.a = alpha;
			renderer.color = color;
		}
	}
}
