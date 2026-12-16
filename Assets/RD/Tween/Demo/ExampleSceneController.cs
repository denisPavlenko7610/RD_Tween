using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;
using TweenApi = RD.Tween.Tween;
using RD.Tween.Internal;

namespace RD.Tween.Examples
{
	[RequireComponent(typeof(UIDocument))]
	public sealed class ExampleSceneController : MonoBehaviour
	{
		private const string LaunchButtonName = "launch";
		private const string CompareButtonName = "compare";
		private const string YoyoButtonName = "yoyo";
		private const string FeedbackButtonName = "feedback";
		private const string AwaitButtonName = "await";
		private const string PauseButtonName = "pause";
		private const string ResumeButtonName = "resume";
		private const string RewindButtonName = "rewind";
		private const string CompleteButtonName = "complete";
		private const string KillButtonName = "kill";
		private const string ShipName = "ship";
		private const string ShipGlowName = "ship-glow";
		private const string AlertName = "alert";
		private const string LinearMarkerName = "marker-linear";
		private const string BackMarkerName = "marker-back";
		private const string BounceMarkerName = "marker-bounce";
		private const string StateLabelName = "state";
		private const string StatusLabelName = "status";
		private const string StatusClass = "status";
		private const string SuccessStatusClass = "status--success";
		private const string BusyStatusClass = "status--busy";
		private const string MutedStatusClass = "status--muted";
		private const string ErrorStatusClass = "status--error";
		private const string MainTweenId = "tween-example-main";
		private const float StateRefreshInterval = 0.1f;
		private const float StartPosition = 7f;
		private const float EndPosition = 80f;
		private const float LaunchDuration = 1.15f;
		private const float FadeDuration = 0.35f;
		private const float CompareDuration = 1.25f;
		private const float FeedbackDuration = 0.18f;
		private const float GlowRestOpacity = 0.15f;
		private const float GlowPeakOpacity = 1f;
		private const float SequenceGap = 0.15f;
		private const float GlowOffset = 4f;
		private const float AlertRestOpacity = 0.15f;
		private const float AlertPeakOpacity = 1f;
		private const float BorderRestWidth = 1f;
		private const float BorderPeakWidth = 5f;
		private const int ButtonCount = 10;
		private const int FeedbackYoyoLoops = 2;
		private const string PositionFormat = "0.0";
		private const string NormalizedFormat = "0.00";

		[SerializeField] private UIDocument _document;

		private readonly List<Button> _buttons = new();
		private readonly StringBuilder _stateText = new();
		private VisualElement _boundRoot;
		private CancellationTokenSource _bindingLifetime;
		private TweenCore _feedback;
		private float _refreshAt;

		private VisualElement _ship;
		private VisualElement _shipGlow;
		private VisualElement _alert;
		private VisualElement _linearMarker;
		private VisualElement _backMarker;
		private VisualElement _bounceMarker;
		private Label _state;
		private Label _status;
		private Button _awaitButton;
		private TweenCore _activeTween;
		private float _shipPosition;
		private float _shipGlowOpacity;
		private float _alertAmount;
		private float _linearPosition;
		private float _backPosition;
		private float _bouncePosition;

		private void OnEnable()
		{
			_document ??= GetComponent<UIDocument>();
		}

		private void Update()
		{
			VisualElement root = _document != null && _document.isActiveAndEnabled
				? _document.rootVisualElement
				: null;
			if (root?.panel == null)
			{
				ReleaseView();
				return;
			}

			if (!ReferenceEquals(root, _boundRoot))
			{
				ReleaseView();
				try
				{
					Bind(root);
				}
				catch (InvalidOperationException exception)
				{
					enabled = false;
					UnityLogger.LogException(exception, this);
					return;
				}

				_boundRoot = root;
				_bindingLifetime = new CancellationTokenSource();
				root.RegisterCallback<DetachFromPanelEvent>(OnViewDetached);
				ResetVisuals();
				SetStatus("Ready", SuccessStatusClass);
			}

			if (Time.unscaledTime >= _refreshAt)
			{
				_refreshAt = Time.unscaledTime + StateRefreshInterval;
				RefreshState();
			}
		}

		private void OnDisable() => ReleaseView();

		private void OnViewDetached(DetachFromPanelEvent evt)
		{
			if (ReferenceEquals(evt.target, _boundRoot))
			{
				ReleaseView();
			}
		}

		private void ReleaseView()
		{
			if (_boundRoot == null)
			{
				return;
			}

			_boundRoot.UnregisterCallback<DetachFromPanelEvent>(OnViewDetached);
			_boundRoot = null;
			CancellationTokenSource lifetime = _bindingLifetime;
			_bindingLifetime = null;
			lifetime.Cancel();
			lifetime.Dispose();

			Unbind();
			StopActive();
			_feedback?.Kill();
			_feedback = null;
			_awaitButton = null;
			_ship = _shipGlow = _alert = _linearMarker = _backMarker = _bounceMarker = null;
			_state = _status = null;
		}

		private void Bind(VisualElement root)
		{
			Button launch = Require<Button>(root, LaunchButtonName);
			Button compare = Require<Button>(root, CompareButtonName);
			Button yoyo = Require<Button>(root, YoyoButtonName);
			Button feedback = Require<Button>(root, FeedbackButtonName);
			_awaitButton = Require<Button>(root, AwaitButtonName);
			Button pause = Require<Button>(root, PauseButtonName);
			Button resume = Require<Button>(root, ResumeButtonName);
			Button rewind = Require<Button>(root, RewindButtonName);
			Button complete = Require<Button>(root, CompleteButtonName);
			Button kill = Require<Button>(root, KillButtonName);

			_ship = Require<VisualElement>(root, ShipName);
			_shipGlow = Require<VisualElement>(root, ShipGlowName);
			_alert = Require<VisualElement>(root, AlertName);
			_linearMarker = Require<VisualElement>(root, LinearMarkerName);
			_backMarker = Require<VisualElement>(root, BackMarkerName);
			_bounceMarker = Require<VisualElement>(root, BounceMarkerName);
			_state = Require<Label>(root, StateLabelName);
			_status = Require<Label>(root, StatusLabelName);

			_buttons.Add(launch);
			_buttons.Add(compare);
			_buttons.Add(yoyo);
			_buttons.Add(feedback);
			_buttons.Add(_awaitButton);
			_buttons.Add(pause);
			_buttons.Add(resume);
			_buttons.Add(rewind);
			_buttons.Add(complete);
			_buttons.Add(kill);

			launch.clicked += PlayLaunch;
			compare.clicked += CompareEases;
			yoyo.clicked += PlayYoyo;
			feedback.clicked += PlayFeedback;
			_awaitButton.clicked += AwaitLaunch;
			pause.clicked += Pause;
			resume.clicked += Resume;
			rewind.clicked += Rewind;
			complete.clicked += Complete;
			kill.clicked += Kill;


		}

		private void Unbind()
		{
			if (_buttons.Count != ButtonCount)
			{
				return;
			}

			_buttons[0].clicked -= PlayLaunch;
			_buttons[1].clicked -= CompareEases;
			_buttons[2].clicked -= PlayYoyo;
			_buttons[3].clicked -= PlayFeedback;
			_buttons[4].clicked -= AwaitLaunch;
			_buttons[5].clicked -= Pause;
			_buttons[6].clicked -= Resume;
			_buttons[7].clicked -= Rewind;
			_buttons[8].clicked -= Complete;
			_buttons[9].clicked -= Kill;
			_buttons.Clear();
		}

		private void PlayLaunch() => Run(StartLaunch, "Launch sequence started");

		private void CompareEases() => Run(StartEaseComparison, "Three easing curves started together");

		private void PlayYoyo() => Run(StartYoyo, "Infinite yoyo started");

		private void PlayFeedback() => Run(StartFeedback, "Unscaled feedback played");

		private void Pause() => Run(() => RequireActive().Pause(), "Paused");

		private void Resume() => Run(() => RequireActive().Resume(), "Resumed");

		private void Rewind() => Run(() => RequireActive().Rewind(), "Rewound and paused at the start");

		private void Complete() => Run(() => RequireActive().Complete(), "Completed immediately");

		private void Kill() => Run(() => RequireActive().Kill(), "Killed without forcing the end value");

		private TweenCore StartLaunch()
		{
			StopActive();
			ResetShip();

			PropertyTween<float> move = TweenApi.To(
					this,
					() => _shipPosition,
					SetShipPosition,
					EndPosition,
					LaunchDuration,
					autoPlay: false
				)
				.SetEase(EaseType.OutCubic);

			PropertyTween<float> glow = TweenApi.To(
					this,
					() => _shipGlowOpacity,
					SetShipGlow,
					GlowPeakOpacity,
					FadeDuration,
					autoPlay: false
				)
				.From(GlowRestOpacity)
				.SetEase(EaseType.OutQuad);

			TweenSequence sequence = TweenApi.Sequence()
				.Append(move)
				.Join(glow)
				.AppendInterval(SequenceGap);

			sequence
				.SetTarget(this)
				.SetId(MainTweenId)
				.OnComplete(() => SetStatus("Launch sequence completed", SuccessStatusClass))
				.Play();

			_activeTween = sequence;
			return sequence;
		}

		private TweenCore StartEaseComparison()
		{
			StopActive();
			ResetMarkers();

			PropertyTween<float> linear = CreateMarkerTween(
				() => _linearPosition,
				value => SetMarkerPosition(_linearMarker, value, ref _linearPosition),
				EaseType.Linear
			);

			PropertyTween<float> back = CreateMarkerTween(
				() => _backPosition,
				value => SetMarkerPosition(_backMarker, value, ref _backPosition),
				EaseType.OutBack
			);

			PropertyTween<float> bounce = CreateMarkerTween(
				() => _bouncePosition,
				value => SetMarkerPosition(_bounceMarker, value, ref _bouncePosition),
				EaseType.OutBounce
			);

			TweenSequence sequence = TweenApi.Sequence()
				.Append(linear)
				.Join(back)
				.Join(bounce);
			sequence.SetTarget(this).SetId(MainTweenId).Play();

			_activeTween = sequence;
			return sequence;
		}

		private TweenCore StartYoyo()
		{
			StopActive();
			ResetShip();

			TweenCore tween = TweenApi.To(
					this,
					() => _shipPosition,
					SetShipPosition,
					EndPosition,
					LaunchDuration
				)
				.From(StartPosition)
				.SetEase(EaseType.InOutSine)
				.SetLoops(-1, TweenLoopType.Yoyo)
				.SetId(MainTweenId);

			_activeTween = tween;
			return tween;
		}

		private TweenCore StartFeedback()
		{
			_feedback?.Kill();
			_alertAmount = 0f;

			_feedback = TweenApi.To(
					this,
					() => _alertAmount,
					SetAlert,
					1f,
					FeedbackDuration
				)
				.SetEase(EaseType.OutQuad)
				.SetLoops(FeedbackYoyoLoops, TweenLoopType.Yoyo)
				.SetUpdate(unscaledTime: true);
			return _feedback;
		}

		private async void AwaitLaunch()
		{
			CancellationToken token = _bindingLifetime.Token;
			_awaitButton.SetEnabled(false);
			SetStatus("Awaiting launch...", BusyStatusClass);
			TweenCore tween = null;

			try
			{
				tween = StartLaunch();
				await tween.WaitForCompletionAsync(token);
				if (!token.IsCancellationRequested && ReferenceEquals(tween, _activeTween))
				{
					SetStatus(
						tween.IsComplete ? "Await resumed after completion" : "Await resumed after kill",
						tween.IsComplete ? SuccessStatusClass : MutedStatusClass
					);
				}
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
			}
			catch (Exception exception)
			{
				if (!token.IsCancellationRequested && (tween == null || ReferenceEquals(tween, _activeTween)))
				{
					SetStatus(exception.Message, ErrorStatusClass);
				}

				UnityLogger.LogException(exception, this);
			}
			finally
			{
				if (!token.IsCancellationRequested)
				{
					_awaitButton.SetEnabled(true);
				}
			}
		}

		private PropertyTween<float> CreateMarkerTween(Func<float> getter, Action<float> setter, EaseType ease) =>
			TweenApi.To(
					this,
					getter,
					setter,
					EndPosition,
					CompareDuration,
					autoPlay: false
				)
				.From(StartPosition)
				.SetEase(ease);

		private TweenCore RequireActive()
		{
			return _activeTween ?? throw new InvalidOperationException("Start Launch, Compare, or Yoyo first.");
		}

		private void StopActive()
		{
			if (_activeTween != null && !_activeTween.IsKilled)
			{
				_activeTween.Kill();
			}

			_activeTween = null;
		}

		private void ResetVisuals()
		{
			ResetShip();
			ResetMarkers();
			SetAlert(0f);
			RefreshState();
		}

		private void ResetShip()
		{
			SetShipPosition(StartPosition);
			SetShipGlow(GlowRestOpacity);
		}

		private void ResetMarkers()
		{
			SetMarkerPosition(_linearMarker, StartPosition, ref _linearPosition);
			SetMarkerPosition(_backMarker, StartPosition, ref _backPosition);
			SetMarkerPosition(_bounceMarker, StartPosition, ref _bouncePosition);
		}

		private void SetShipPosition(float value)
		{
			_shipPosition = value;
			_ship.style.left = Length.Percent(value);
			_shipGlow.style.left = Length.Percent(value - GlowOffset);
		}

		private void SetShipGlow(float value)
		{
			_shipGlowOpacity = value;
			_shipGlow.style.opacity = value;
		}

		private void SetAlert(float value)
		{
			_alertAmount = value;
			_alert.style.opacity = Mathf.Lerp(AlertRestOpacity, AlertPeakOpacity, value);

			float border = Mathf.Lerp(BorderRestWidth, BorderPeakWidth, value);
			_alert.style.borderTopWidth = border;
			_alert.style.borderRightWidth = border;
			_alert.style.borderBottomWidth = border;
			_alert.style.borderLeftWidth = border;
		}

		private static void SetMarkerPosition(VisualElement marker, float value, ref float storage)
		{
			storage = value;
			marker.style.left = Length.Percent(value);
		}

		private void RefreshState()
		{
			if (_state == null)
			{
				return;
			}

			StringBuilder text = _stateText.Clear();
			text.Append("State: ")
				.Append(_activeTween?.State.ToString() ?? "None")
				.Append("\nPosition: ")
				.Append(_shipPosition.ToString(PositionFormat))
				.Append("%\nNormalized: ")
				.Append((_activeTween?.NormalizedPosition ?? 0f).ToString(NormalizedFormat))
				.Append("\nLoops done: ")
				.Append(_activeTween?.LoopsDone ?? 0)
				.Append("\nActive standalone tweens: ")
				.Append(TweenApi.ActiveCount())
				.Append("\nMain ID active: ")
				.Append(TweenApi.IsTweeningId(MainTweenId));

			_state.text = text.ToString();
		}

		private void Run(Func<TweenCore> operation, string successMessage)
		{
			try
			{
				operation();
				SetStatus(successMessage, SuccessStatusClass);
			}
			catch (Exception exception)
			{
				SetStatus(exception.Message, ErrorStatusClass);
				UnityLogger.LogException(exception, this);
			}
		}

		private void SetStatus(string message, string className)
		{
			_status.text = message;
			_status.ClearClassList();
			_status.AddToClassList(StatusClass);
			_status.AddToClassList(className);
		}

		private static T Require<T>(VisualElement root, string name) where T : VisualElement => root.Q<T>(name)
			?? throw new InvalidOperationException($"ExampleView.uxml requires a {typeof(T).Name} named '{name}'.");
	}
}