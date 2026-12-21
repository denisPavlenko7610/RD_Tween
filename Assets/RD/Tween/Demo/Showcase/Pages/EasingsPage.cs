using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TweenApi = RD.Tween.Tween;

namespace RD.Tween.Examples
{
	/// <summary>Every easing curve, each driven by its own tween on one shared looping sequence.</summary>
	internal sealed class EasingsPage : ShowcasePage
	{
		private const float Duration = 1.6f;
		private const float Pause = 0.6f;

		private readonly List<Cell> _cells = new();
		private EaseCurveElement _focusCurve;
		private VisualElement _focusBall;
		private VisualElement _focusSquare;
		private VisualElement _focusTrack;
		private Label _focusName;
		private Label _focusCode;
		private EaseType _focusEase = EaseType.OutBack;
		private float _clock;
		private float _focusClock;
		private float _focusValue;
		private TweenCore _grid;
		private TweenCore _focus;

		public EasingsPage(ShowcaseContext context) : base(context)
		{
		}

		public override string Title => "31 easing curves";

		public override string Subtitle => "Every curve below is a real tween. Click one to inspect it.";

		public override string Snippet => "Tween.To(this, getter, setter, 1f, 0.6f).SetEase(EaseType.OutBack);";

		protected override void Construct(VisualElement root)
		{
			root.AddToClassList("page--row");

			VisualElement focus = ShowcaseUI.Card("SELECTED", "focus-card");
			_focusName = ShowcaseUI.Text(string.Empty, "focus-name");
			focus.Add(_focusName);

			_focusCurve = new EaseCurveElement(_focusEase) { LineWidth = 4f, CurveColor = ShowcaseUI.Cyan };
			_focusCurve.AddToClassList("focus-curve");
			focus.Add(_focusCurve);

			_focusTrack = ShowcaseUI.Box("focus-track");
			_focusBall = ShowcaseUI.Box("focus-ball");
			_focusTrack.Add(_focusBall);
			focus.Add(_focusTrack);

			VisualElement squares = ShowcaseUI.Box("focus-squares");
			_focusSquare = ShowcaseUI.Box("focus-square");
			squares.Add(_focusSquare);
			focus.Add(squares);

			_focusCode = ShowcaseUI.Code(string.Empty);
			focus.Add(_focusCode);
			root.Add(focus);

			VisualElement grid = ShowcaseUI.Box("ease-grid");
			foreach (EaseType ease in Enum.GetValues(typeof(EaseType)))
			{
				var cell = new Cell(ease);
				EaseType captured = ease;
				cell.Root.RegisterCallback<ClickEvent>(_ => Select(captured));
				grid.Add(cell.Root);
				_cells.Add(cell);
			}

			root.Add(grid);
		}

		public override void Enter()
		{
			StartGrid();
			Select(_focusEase);
		}

		private void StartGrid()
		{
			TweenSequence sequence = TweenApi.Sequence();
			sequence.Append(TweenApi.To(this, () => _clock, value => _clock = value, 1f, Duration, autoPlay: false).From(0f).SetEase(EaseType.Linear));

			foreach (Cell cell in _cells)
			{
				Cell captured = cell;
				PropertyTween<float> tween = TweenApi.To(
						this,
						() => captured.Value,
						value => captured.Set(_clock, value),
						1f,
						Duration,
						autoPlay: false
					)
					.From(0f)
					.SetEase(cell.Ease);
				sequence.Join(tween);
			}

			sequence.AppendInterval(Pause);
			_grid = sequence.SetTarget(this).SetLoops(-1).Play();
		}

		private void Select(EaseType ease)
		{
			_focusEase = ease;
			foreach (Cell cell in _cells)
			{
				cell.Root.EnableInClassList("ease-cell--active", cell.Ease == ease);
			}

			_focusName.text = ease.ToString();
			_focusCurve.Ease = ease;
			_focusCode.text = $".SetEase(EaseType.{ease})";

			_focus?.Kill();
			TweenSequence sequence = TweenApi.Sequence()
				.Append(TweenApi.To(this, () => _focusClock, value => _focusClock = value, 1f, Duration, autoPlay: false).From(0f).SetEase(EaseType.Linear))
				.Join(
					TweenApi.To(this, () => _focusValue, SetFocusValue, 1f, Duration, autoPlay: false)
						.From(0f)
						.SetEase(ease)
				)
				.AppendInterval(Pause);
			_focus = sequence.SetTarget(this).SetLoops(-1).Play();
		}

		private void SetFocusValue(float value)
		{
			_focusValue = value;
			_focusCurve.SetProgress(_focusClock, value);

			float travel = Mathf.Max(0f, _focusTrack.resolvedStyle.width - 36f);
			ShowcaseUI.SetTranslate(_focusBall, travel * value, 0f);
			ShowcaseUI.SetScale(_focusSquare, Mathf.LerpUnclamped(0.35f, 1f, value));
			ShowcaseUI.SetRotation(_focusSquare, Mathf.LerpUnclamped(0f, 180f, value));
		}

		public override void Exit()
		{
			base.Exit();
			_grid = null;
			_focus = null;
		}

		private sealed class Cell
		{
			private readonly EaseCurveElement _curve;

			public Cell(EaseType ease)
			{
				Ease = ease;
				Root = ShowcaseUI.Box("ease-cell");
				_curve = new EaseCurveElement(ease);
				Root.Add(_curve);
				Root.Add(ShowcaseUI.Text(ease.ToString(), "ease-name"));
			}

			public EaseType Ease { get; }

			public VisualElement Root { get; }

			public float Value { get; private set; }

			public void Set(float time, float value)
			{
				Value = value;
				_curve.SetProgress(time, value);
			}
		}
	}
}
