using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;
using TweenApi = RD.Tween.Tween;

namespace RD.Tween.Examples
{
	/// <summary>Linear async flow: each step awaits a tween, the current code line lights up, and cancellation is safe.</summary>
	internal sealed class AsyncPage : ShowcasePage
	{
		private static readonly string[] Lines =
		{
			"await panel.FadeIn(0.35f).WaitForCompletionAsync(token);",
			"await coins.CountTo(500, 0.9f).WaitForCompletionAsync(token);",
			"await badge.Pulse().SetLoops(-1, Yoyo).WaitForLoopsAsync(4, token);",
			"await panel.FadeOut(0.3f).WaitForCompletionAsync(token);"
		};

		private readonly Label[] _lines = new Label[Lines.Length];
		private CancellationTokenSource _run;
		private VisualElement _panel;
		private VisualElement _badge;
		private Label _counter;
		private Label _log;
		private float _alpha;
		private float _count;
		private float _pulse;

		public AsyncPage(ShowcaseContext context) : base(context)
		{
		}

		public override string Title => "async / await";

		public override string Subtitle => "Write animation flows top to bottom with Unity's Awaitable. Cancellation stops the waiter, not your game.";

		public override string Snippet => "await tween.WaitForCompletionAsync(destroyCancellationToken);";

		protected override void Construct(VisualElement root)
		{
			root.AddToClassList("page--row");

			VisualElement codeCard = ShowcaseUI.Card("CODE", "grow");
			codeCard.Add(ShowcaseUI.Text("async Awaitable ShowRewardAsync(CancellationToken token)\n{", "code-line", "code-line--plain"));
			for (int i = 0; i < Lines.Length; i++)
			{
				_lines[i] = ShowcaseUI.Text("    " + Lines[i], "code-line");
				codeCard.Add(_lines[i]);
			}

			codeCard.Add(ShowcaseUI.Text("}", "code-line", "code-line--plain"));

			VisualElement buttons = ShowcaseUI.Box("btn-row", "spaced");
			buttons.Add(ShowcaseUI.Button("Run", Run, "btn--primary", "btn--small"));
			buttons.Add(ShowcaseUI.Button("Cancel", Cancel, "btn--small", "btn--danger"));
			codeCard.Add(buttons);

			_log = ShowcaseUI.Text(string.Empty, "log");
			codeCard.Add(_log);
			root.Add(codeCard);

			VisualElement previewCard = ShowcaseUI.Card("RESULT", "preview-card");
			VisualElement stage = ShowcaseUI.Box("async-stage");
			_panel = ShowcaseUI.Box("async-panel");
			_panel.Add(ShowcaseUI.Text("QUEST COMPLETE", "async-title"));
			_counter = ShowcaseUI.Text("0", "async-counter");
			_panel.Add(_counter);
			_badge = ShowcaseUI.Box("async-badge");
			_badge.Add(ShowcaseUI.Text("NEW", "async-badge-text"));
			_panel.Add(_badge);
			stage.Add(_panel);
			previewCard.Add(stage);
			root.Add(previewCard);
		}

		public override void Enter()
		{
			Run();
		}

		public override void Exit()
		{
			Cancel();
			base.Exit();
		}

		public override void Dispose()
		{
			Cancel();
			base.Dispose();
		}

		private void Run()
		{
			Cancel();
			_run = new CancellationTokenSource();
			_ = LoopAsync(_run.Token);
		}

		private void Cancel()
		{
			if (_run == null)
			{
				return;
			}

			_run.Cancel();
			_run.Dispose();
			_run = null;
			TweenApi.Kill(this);
			Highlight(-1);
			Log("Cancelled: the waiter stopped and the page killed its own tweens.");
		}

		private async Awaitable LoopAsync(CancellationToken token)
		{
			try
			{
				while (!token.IsCancellationRequested)
				{
					await ShowRewardAsync(token);
					Highlight(-1);
					Log("Done. Restarting in 0.6 s...");
					await Awaitable.WaitForSecondsAsync(0.6f, token);
				}
			}
			catch (OperationCanceledException)
			{
			}
		}

		private async Awaitable ShowRewardAsync(CancellationToken token)
		{
			SetAlpha(0f);
			SetCount(0f);
			SetPulse(0f);

			Highlight(0);
			Log("Fading in...");
			await TweenApi.To(this, () => _alpha, SetAlpha, 1f, 0.35f).SetEase(EaseType.OutQuad).WaitForCompletionAsync(token);

			Highlight(1);
			Log("Counting...");
			await TweenApi.To(this, () => _count, SetCount, 500f, 0.9f).SetEase(EaseType.OutCubic).WaitForCompletionAsync(token);

			Highlight(2);
			Log("Pulsing until 4 loops are done...");
			TweenCore pulse = TweenApi.To(this, () => _pulse, SetPulse, 1f, 0.22f)
				.SetEase(EaseType.OutQuad)
				.SetLoops(-1, TweenLoopType.Yoyo);
			await pulse.WaitForLoopsAsync(4, token);
			pulse.Kill();
			SetPulse(0f);

			Highlight(3);
			Log("Fading out...");
			await TweenApi.To(this, () => _alpha, SetAlpha, 0f, 0.3f).SetEase(EaseType.InQuad).WaitForCompletionAsync(token);
		}

		private void Highlight(int index)
		{
			for (int i = 0; i < _lines.Length; i++)
			{
				_lines[i].EnableInClassList("code-line--active", i == index);
				_lines[i].EnableInClassList("code-line--done", index >= 0 && i < index);
			}
		}

		private void Log(string message)
		{
			_log.text = message;
		}

		private void SetAlpha(float value)
		{
			_alpha = value;
			_panel.style.opacity = value;
			ShowcaseUI.SetTranslate(_panel, 0f, (1f - value) * 30f);
		}

		private void SetCount(float value)
		{
			_count = value;
			_counter.text = Mathf.RoundToInt(value).ToString();
		}

		private void SetPulse(float value)
		{
			_pulse = value;
			ShowcaseUI.SetScale(_badge, 1f + value * 0.3f);
		}
	}
}
