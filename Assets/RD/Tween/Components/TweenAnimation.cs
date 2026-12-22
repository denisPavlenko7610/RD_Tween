using System;
using UnityEngine;
using UnityEngine.Events;
#if RD_UGUI
using UnityEngine.UI;
#endif

namespace RDTween
{
	public enum TweenAnimationKind
	{
		Move = 0,
		LocalMove = 1,
		LocalRotate = 2,
		Scale = 3,
		AnchoredPosition = 4,
		SizeDelta = 5,
		Fade = 6,
		Color = 7,
		PunchScale = 8,
		ShakePosition = 9,
		Path = 10
	}

	/// <summary>One tween set up in the Inspector. The public methods can be wired to buttons and events.</summary>
	[AddComponentMenu("RD Tween/Tween Animation")]
	public sealed class TweenAnimation : MonoBehaviour
	{
		[SerializeField] internal TweenAnimationKind kind = TweenAnimationKind.Scale;
		[SerializeField] internal Vector3 vector = Vector3.one;
		[SerializeField] internal float alpha;
		[SerializeField] internal Color color = Color.white;
		[Tooltip("Local positions to pass through, after the current one.")]
		[SerializeField] internal Vector3[] waypoints = Array.Empty<Vector3>();
		[SerializeField] internal bool smooth = true;
		[Tooltip("Add the value to the current one instead of replacing it.")]
		[SerializeField] internal bool relative;
		[Tooltip("Start at the value and animate to the current one.")]
		[SerializeField] internal bool from;
		[SerializeField, Min(0f)] internal float duration = 0.3f;
		[SerializeField, Min(0f)] internal float delay;
		[SerializeField] internal EaseType ease = EaseType.OutQuad;
		[SerializeField] internal bool useCurve;
		[SerializeField] internal AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		[Tooltip("-1 loops forever.")]
		[SerializeField] internal int loops = 1;
		[SerializeField] internal TweenLoopType loopType = TweenLoopType.Restart;
		[SerializeField] internal bool unscaledTime;
		[SerializeField] internal bool playOnEnable = true;
		[SerializeField, Range(1, 50)] internal int vibrato = 10;
		[SerializeField] internal UnityEvent onComplete = new();

		private TweenCore _tween;
		private bool _resume;

		/// <summary>The running tween, or null before the first play.</summary>
		public TweenCore Tween => _tween;

		private void OnEnable()
		{
			if (playOnEnable)
			{
				Restart();
			}
			else if (_resume)
			{
				_tween?.Resume();
			}
		}

		private void OnDisable()
		{
			_resume = _tween is { IsKilled: false, IsPlaying: true };
			if (_resume)
			{
				_tween.Pause();
			}
		}

		private void OnDestroy() => Kill();

		public void Play() => Ensure()?.Play();

		public void PlayBackwards() => Ensure()?.PlayBackwards();

		public void Restart() => Ensure()?.Restart();

		public void Pause()
		{
			if (_tween is { IsKilled: false })
			{
				_tween.Pause();
			}
		}

		public void Rewind()
		{
			if (_tween is { IsKilled: false })
			{
				_tween.Rewind();
			}
		}

		public void Kill()
		{
			if (_tween is { IsKilled: false })
			{
				_tween.Kill();
			}

			_tween = null;
		}

		// Built once and replayed, so relative and from animations never drift.
		private TweenCore Ensure()
		{
			if (_tween is { IsKilled: false })
			{
				return _tween;
			}

			_tween = Create();
			if (_tween == null)
			{
				Debug.LogError($"Tween Animation '{kind}' has no suitable component or path points on '{name}'.", this);
				return null;
			}

			Configure(_tween);
			_tween.SetUpdate(unscaledTime).OnComplete(onComplete.Invoke);
			return _tween;
		}

		private void Configure(TweenCore tween)
		{
			bool incremental = loopType == TweenLoopType.Incremental
				&& kind is TweenAnimationKind.PunchScale or TweenAnimationKind.ShakePosition;
			tween.SetDelay(delay)
				.SetLoops(loops == 0 ? 1 : Math.Max(loops, -1), incremental ? TweenLoopType.Restart : loopType);
		}

#if UNITY_EDITOR
		// A separate tween without events. The caller ticks it, then kills it and calls restore.
		internal TweenCore CreatePreview(out Action restore)
		{
			restore = Snapshot();
			TweenCore tween = Create();
			if (tween != null)
			{
				Configure(tween);
				tween.BeginPreview();
			}

			return tween;
		}

		// Everything an animation can write.
		private Action Snapshot()
		{
			Transform t = transform;
			Vector3 position = t.localPosition;
			Quaternion rotation = t.localRotation;
			Vector3 scale = t.localScale;
			RectTransform rect = t as RectTransform;
			Vector2 anchored = rect != null ? rect.anchoredPosition : default;
			Vector2 size = rect != null ? rect.sizeDelta : default;
			TryGetComponent(out CanvasGroup group);
			float alpha = group != null ? group.alpha : 0f;
			TryGetComponent(out SpriteRenderer sprite);
			Color spriteColor = sprite != null ? sprite.color : default;
#if RD_UGUI
			TryGetComponent(out Graphic graphic);
			Color graphicColor = graphic != null ? graphic.color : default;
#endif

			return () =>
			{
				if (t == null)
				{
					return;
				}

				t.localPosition = position;
				t.localRotation = rotation;
				t.localScale = scale;
				if (rect != null)
				{
					rect.sizeDelta = size;
					rect.anchoredPosition = anchored;
				}

				if (group != null)
				{
					group.alpha = alpha;
				}

				if (sprite != null)
				{
					sprite.color = spriteColor;
				}
#if RD_UGUI
				if (graphic != null)
				{
					graphic.color = graphicColor;
				}
#endif
			};
		}
#endif

		private TweenCore Create()
		{
			Transform t = transform;
			RectTransform rect = t as RectTransform;
			switch (kind)
			{
				case TweenAnimationKind.Move:
					return Property(() => t.position, v => t.position = v, vector, Add, end => t.MoveTo(end, duration));
				case TweenAnimationKind.LocalMove:
					return Property(() => t.localPosition, v => t.localPosition = v, vector, Add, end => t.LocalMoveTo(end, duration));
				case TweenAnimationKind.Scale:
					return Property(() => t.localScale, v => t.localScale = v, vector, Add, end => t.ScaleTo(end, duration));
				case TweenAnimationKind.LocalRotate:
					return Rotation();
				case TweenAnimationKind.AnchoredPosition:
					return rect == null ? null : Property(() => rect.anchoredPosition, v => rect.anchoredPosition = v,
						(Vector2)vector, Add, end => rect.AnchoredPositionTo(end, duration));
				case TweenAnimationKind.SizeDelta:
					return rect == null ? null : Property(() => rect.sizeDelta, v => rect.sizeDelta = v,
						(Vector2)vector, Add, end => rect.SizeDeltaTo(end, duration));
				case TweenAnimationKind.Fade:
					return Fade();
				case TweenAnimationKind.Color:
					return Tint();
				case TweenAnimationKind.PunchScale:
					return t.PunchScale(vector, duration, vibrato);
				case TweenAnimationKind.ShakePosition:
					return t.ShakeLocalPosition(vector, duration, vibrato);
				case TweenAnimationKind.Path:
					return waypoints.Length == 0 ? null : Eased(t.LocalPathTo(PathPoints(), duration, smooth));
				default:
					return null;
			}
		}

		private TweenCore Property<T>(Func<T> read, Action<T> write, T value, Func<T, T, T> add, Func<T, PropertyTween<T>> create)
		{
			T current = read();
			T end = relative ? add(current, value) : value;
			if (from)
			{
				write(end);
				end = current;
			}

			return Eased(create(end));
		}

		// The waypoints as local positions.
		internal Vector3[] PathPoints()
		{
			Vector3 offset = relative ? transform.localPosition : Vector3.zero;
			Vector3[] points = new Vector3[waypoints.Length];
			for (int index = 0; index < points.Length; index++)
			{
				points[index] = waypoints[index] + offset;
			}

			return points;
		}

		private TweenCore Rotation()
		{
			Transform t = transform;
			Quaternion current = t.localRotation;
			if (relative)
			{
				// RotateBy keeps full turns.
				if (from)
				{
					t.localRotation = current * Quaternion.Euler(vector);
				}

				return Eased(t.LocalRotateBy(from ? -vector : vector, duration));
			}

			Quaternion end = Quaternion.Euler(vector);
			if (from)
			{
				t.localRotation = end;
				end = current;
			}

			return Eased(t.LocalRotateTo(end, duration));
		}

		private TweenCore Fade()
		{
			if (TryGetComponent(out CanvasGroup group))
			{
				return Property(() => group.alpha, v => group.alpha = v, alpha, Add, end => group.FadeTo(end, duration));
			}
#if RD_UGUI
			if (TryGetComponent(out Graphic graphic))
			{
				return Property(() => graphic.color.a, v => graphic.color = WithAlpha(graphic.color, v), alpha, Add,
					end => graphic.FadeTo(end, duration));
			}
#endif
			if (TryGetComponent(out SpriteRenderer sprite))
			{
				return Property(() => sprite.color.a, v => sprite.color = WithAlpha(sprite.color, v), alpha, Add,
					end => sprite.FadeTo(end, duration));
			}

			return null;
		}

		private TweenCore Tint()
		{
#if RD_UGUI
			if (TryGetComponent(out Graphic graphic))
			{
				return Property(() => graphic.color, v => graphic.color = v, color, Add, end => graphic.ColorTo(end, duration));
			}
#endif
			if (TryGetComponent(out SpriteRenderer sprite))
			{
				return Property(() => sprite.color, v => sprite.color = v, color, Add, end => sprite.ColorTo(end, duration));
			}

			return null;
		}

		private PropertyTween<T> Eased<T>(PropertyTween<T> tween) =>
			useCurve ? tween.SetEase(curve) : tween.SetEase(ease);

		private static Vector3 Add(Vector3 a, Vector3 b) => a + b;

		private static Vector2 Add(Vector2 a, Vector2 b) => a + b;

		private static float Add(float a, float b) => a + b;

		private static Color Add(Color a, Color b) => a + b;

		private static Color WithAlpha(Color value, float a)
		{
			value.a = a;
			return value;
		}
	}
}
