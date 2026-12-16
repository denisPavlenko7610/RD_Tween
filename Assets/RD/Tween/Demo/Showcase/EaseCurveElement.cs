using UnityEngine;
using UnityEngine.UIElements;

namespace RD.Tween.Examples
{
	/// <summary>Draws an easing curve and a dot at the current (time, value) of a running tween.</summary>
	internal sealed class EaseCurveElement : VisualElement
	{
		private const int Segments = 64;

		private EaseType _ease;
		private float _time;
		private float _value;

		public EaseCurveElement(EaseType ease)
		{
			_ease = ease;
			AddToClassList("ease-curve");
			generateVisualContent += Draw;
		}

		public Color CurveColor { get; set; } = ShowcaseUI.Accent;

		public float LineWidth { get; set; } = 2.5f;

		public EaseType Ease
		{
			get => _ease;
			set
			{
				_ease = value;
				MarkDirtyRepaint();
			}
		}

		public void SetProgress(float time, float value)
		{
			_time = time;
			_value = value;
			MarkDirtyRepaint();
		}

		private void Draw(MeshGenerationContext context)
		{
			Rect rect = contentRect;
			if (rect.width < 8f || rect.height < 8f)
			{
				return;
			}

			float padX = Mathf.Max(6f, rect.width * 0.06f);
			float x0 = rect.xMin + padX;
			float x1 = rect.xMax - padX;
			float y0 = rect.yMax - rect.height * 0.24f;
			float y1 = rect.yMin + rect.height * 0.24f;

			Vector2 Map(float t, float v) => new(Mathf.Lerp(x0, x1, t), Mathf.LerpUnclamped(y0, y1, v));

			Painter2D painter = context.painter2D;

			painter.lineWidth = 1f;
			painter.strokeColor = new Color(1f, 1f, 1f, 0.08f);
			painter.BeginPath();
			painter.MoveTo(Map(0f, 0f));
			painter.LineTo(Map(1f, 0f));
			painter.MoveTo(Map(0f, 1f));
			painter.LineTo(Map(1f, 1f));
			painter.Stroke();

			painter.lineWidth = LineWidth;
			painter.lineJoin = LineJoin.Round;
			painter.lineCap = LineCap.Round;
			painter.strokeColor = CurveColor;
			painter.BeginPath();
			painter.MoveTo(Map(0f, 0f));
			for (int i = 1; i <= Segments; i++)
			{
				float t = i / (float)Segments;
				painter.LineTo(Map(t, EaseUtility.Evaluate(_ease, t)));
			}

			painter.Stroke();

			Vector2 dot = Map(_time, _value);
			painter.lineWidth = 1f;
			painter.strokeColor = new Color(1f, 1f, 1f, 0.18f);
			painter.BeginPath();
			painter.MoveTo(new Vector2(dot.x, y0));
			painter.LineTo(new Vector2(dot.x, y1));
			painter.Stroke();

			painter.fillColor = Color.white;
			painter.BeginPath();
			painter.Arc(dot, Mathf.Max(3.5f, LineWidth * 1.8f), Angle.Degrees(0f), Angle.Degrees(360f));
			painter.ClosePath();
			painter.Fill();
		}
	}
}
