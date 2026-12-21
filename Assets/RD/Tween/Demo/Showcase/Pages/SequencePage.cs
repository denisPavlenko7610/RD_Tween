using System;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using TweenApi = RD.Tween.Tween;

namespace RD.Tween.Examples
{
	/// <summary>A sequence with Append, Join, Insert and intervals, its timeline, a live playhead and lifecycle controls.</summary>
	internal sealed class SequencePage : ShowcasePage
	{
		private const float Total = 2.4f;
		private const float TrackLabelWidth = 150f;

		private static readonly Track[] Tracks =
		{
			new("Append", "Move", 0f, 0.8f, ShowcaseUI.Cyan),
			new("Join", "Rotate", 0f, 0.6f, ShowcaseUI.Accent),
			new("Insert 0.3s", "Scale up", 0.3f, 0.4f, ShowcaseUI.Green),
			new("Append", "Color", 0.8f, 0.5f, ShowcaseUI.Amber),
			new("Interval", "Wait", 1.3f, 0.4f, ShowcaseUI.Muted),
			new("Append + Join", "Return", 1.7f, 0.7f, ShowcaseUI.Pink)
		};

		private readonly StringBuilder _stateText = new();
		private VisualElement _stage;
		private VisualElement _actor;
		private VisualElement _playhead;
		private VisualElement _timeline;
		private Label _state;
		private Label _speedLabel;
		private TweenCore _sequence;
		private float _x;
		private float _rotation;
		private float _scale = 1f;
		private Color _color = ShowcaseUI.Cyan;
		private float _speed = 1f;
		private bool _loop = true;

		public SequencePage(ShowcaseContext context) : base(context)
		{
		}

		public override string Title => "Sequences & lifecycle";

		public override string Subtitle => "Compose tweens on one timeline, then pause, rewind, seek, speed up or kill it.";

		public override string Snippet => "Tween.Sequence().Append(move).Join(rotate).Insert(0.3f, scale).AppendInterval(0.4f);";

		protected override void Construct(VisualElement root)
		{
			root.AddToClassList("page--column");

			VisualElement top = ShowcaseUI.Box("row", "grow");
			VisualElement stageCard = ShowcaseUI.Card("STAGE", "grow");
			_stage = ShowcaseUI.Box("stage");
			_actor = ShowcaseUI.Box("actor");
			_stage.Add(_actor);
			stageCard.Add(_stage);
			top.Add(stageCard);

			VisualElement controls = ShowcaseUI.Card("CONTROLS", "controls-card");
			VisualElement row1 = ShowcaseUI.Box("btn-row");
			row1.Add(ShowcaseUI.Button("Play", () => _sequence?.Play(), "btn--primary", "btn--small"));
			row1.Add(ShowcaseUI.Button("Pause", () => _sequence?.Pause(), "btn--small"));
			row1.Add(ShowcaseUI.Button("Rewind", () => _sequence?.Rewind(), "btn--small"));
			controls.Add(row1);

			VisualElement row2 = ShowcaseUI.Box("btn-row");
			row2.Add(ShowcaseUI.Button("Complete", () => _sequence?.Complete(), "btn--small"));
			row2.Add(ShowcaseUI.Button("Kill", () => _sequence?.Kill(), "btn--small", "btn--danger"));
			row2.Add(ShowcaseUI.Button("Restart", Rebuild, "btn--small"));
			controls.Add(row2);

			VisualElement row3 = ShowcaseUI.Box("btn-row");
			row3.Add(ShowcaseUI.Button("0.5x", () => SetSpeed(0.5f), "btn--small"));
			row3.Add(ShowcaseUI.Button("1x", () => SetSpeed(1f), "btn--small"));
			row3.Add(ShowcaseUI.Button("2x", () => SetSpeed(2f), "btn--small"));
			controls.Add(row3);

			var loop = new Toggle("Loop forever") { value = _loop };
			loop.AddToClassList("toggle");
			loop.RegisterValueChangedCallback(evt =>
			{
				_loop = evt.newValue;
				Rebuild();
			});
			controls.Add(loop);

			_speedLabel = ShowcaseUI.Text(string.Empty, "muted");
			controls.Add(_speedLabel);
			_state = ShowcaseUI.Text(string.Empty, "state");
			controls.Add(_state);
			top.Add(controls);
			root.Add(top);

			VisualElement timelineCard = ShowcaseUI.Card("TIMELINE");
			_timeline = ShowcaseUI.Box("timeline");
			foreach (Track track in Tracks)
			{
				VisualElement row = ShowcaseUI.Box("track-row");
				row.Add(ShowcaseUI.Text(track.Method, "track-method"));
				VisualElement lane = ShowcaseUI.Box("track-lane");
				VisualElement bar = ShowcaseUI.Box("track-bar");
				bar.style.left = Length.Percent(track.Start / Total * 100f);
				bar.style.width = Length.Percent(track.Duration / Total * 100f);
				bar.style.backgroundColor = track.Color;
				bar.Add(ShowcaseUI.Text(track.Name, "track-name"));
				lane.Add(bar);
				row.Add(lane);
				_timeline.Add(row);
			}

			_playhead = ShowcaseUI.Box("playhead");
			_timeline.Add(_playhead);
			timelineCard.Add(_timeline);
			root.Add(timelineCard);
		}

		public override void Enter()
		{
			Rebuild();
		}

		public override void Tick()
		{
			float position = _sequence is { IsKilled: false } ? _sequence.NormalizedPosition : 0f;
			float lane = Mathf.Max(0f, _timeline.resolvedStyle.width - TrackLabelWidth);
			_playhead.style.left = TrackLabelWidth + lane * Mathf.Clamp01(position);

			StringBuilder text = _stateText.Clear();
			text.Append("State: ").Append(_sequence?.State.ToString() ?? "None")
				.Append("\nPosition: ").Append(position.ToString("0.00"))
				.Append("\nLoops done: ").Append(_sequence?.LoopsDone ?? 0)
				.Append("\nActive tweens: ").Append(TweenApi.ActiveCount());
			_state.text = text.ToString();
		}

		public override void Exit()
		{
			base.Exit();
			_sequence = null;
		}

		private void Rebuild()
		{
			if (_sequence is { IsKilled: false })
			{
				_sequence.Kill();
			}

			SetX(0f);
			SetRotation(0f);
			SetScale(1f);
			SetColor(ShowcaseUI.Cyan);

			TweenSequence sequence = TweenApi.Sequence()
				.Append(Float(() => _x, SetX, 1f, 0.8f).SetEase(EaseType.OutCubic))
				.Join(Float(() => _rotation, SetRotation, 180f, 0.6f).SetEase(EaseType.OutBack))
				.Insert(0.3f, Float(() => _scale, SetScale, 1.35f, 0.4f).SetEase(EaseType.OutQuad))
				.Append(TweenApi.To(this, () => _color, SetColor, ShowcaseUI.Amber, 0.5f, autoPlay: false))
				.AppendInterval(0.4f)
				.Append(Float(() => _x, SetX, 0f, 0.7f).SetEase(EaseType.InOutQuint))
				.Join(Float(() => _rotation, SetRotation, 0f, 0.7f).SetEase(EaseType.InOutQuint))
				.Join(Float(() => _scale, SetScale, 1f, 0.7f).SetEase(EaseType.InOutQuint))
				.Join(TweenApi.To(this, () => _color, SetColor, ShowcaseUI.Cyan, 0.7f, autoPlay: false));

			sequence.SetTarget(this).SetLoops(_loop ? -1 : 1).SetSpeed(_speed);
			_sequence = sequence.Play();
			UpdateSpeedLabel();
		}

		private void SetSpeed(float speed)
		{
			_speed = speed;
			if (_sequence is { IsKilled: false })
			{
				_sequence.SetSpeed(speed);
			}

			UpdateSpeedLabel();
		}

		private void UpdateSpeedLabel()
		{
			_speedLabel.text = $".SetSpeed({_speed:0.0#}f)   .SetLoops({(_loop ? "-1" : "1")})";
		}

		private PropertyTween<float> Float(Func<float> getter, Action<float> setter, float end, float duration) =>
			TweenApi.To(this, getter, setter, end, duration, autoPlay: false);

		private void SetX(float value)
		{
			_x = value;
			float travel = Mathf.Max(0f, _stage.resolvedStyle.width - 260f);
			ShowcaseUI.SetTranslate(_actor, travel * value, 0f);
		}

		private void SetRotation(float value)
		{
			_rotation = value;
			ShowcaseUI.SetRotation(_actor, value);
		}

		private void SetScale(float value)
		{
			_scale = value;
			ShowcaseUI.SetScale(_actor, value);
		}

		private void SetColor(Color value)
		{
			_color = value;
			_actor.style.backgroundColor = value;
		}

		private readonly struct Track
		{
			public Track(string method, string name, float start, float duration, Color color)
			{
				Method = method;
				Name = name;
				Start = start;
				Duration = duration;
				Color = color;
			}

			public string Method { get; }

			public string Name { get; }

			public float Start { get; }

			public float Duration { get; }

			public Color Color { get; }
		}
	}
}
