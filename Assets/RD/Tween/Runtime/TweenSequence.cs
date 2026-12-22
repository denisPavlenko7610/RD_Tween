using System;
using System.Collections.Generic;
using RDTween.Internal;

namespace RDTween
{
	public sealed class TweenSequence : TweenCore<TweenSequence>
	{
		private readonly struct Item
		{
			public readonly TweenCore Tween;
			public readonly double Start;
			// Authoring position among the leaf items, used to order them against callbacks.
			public readonly int Order;

			public Item(TweenCore tween, double start, int order = 0)
			{
				Tween = tween;
				Start = start;
				Order = order;
			}
		}

		private readonly struct Callback
		{
			public readonly Action Action;
			public readonly double Time;
			// Number of items authored before this callback.
			public readonly int Order;

			public Callback(Action action, double time, int order)
			{
				Action = action;
				Time = time;
				Order = order;
			}
		}

		private readonly List<Item> _items = new();
		private List<Item> _timeline;
		private readonly List<Callback> _callbacks = new();
		private List<Callback> _callbackTimeline;
		private long _callbackCursor;
		private double _callbackTime;
		private int _orderLimit = int.MaxValue;
		// Set while playing on from a callback: tweens starting there capture what the callback left.
		private double? _resumedFrom;
		private double _duration;
		private float _publicDuration;
		private double _lastAppendStart;
		private int _appliedCount;

		internal TweenSequence() { }

		public override float Duration => _publicDuration;

		public TweenSequence Append(TweenCore tween)
		{
			double start = _duration;
			AddTween(start, tween);
			_lastAppendStart = start;
			return this;
		}

		public TweenSequence Join(TweenCore tween)
		{
			AddTween(_lastAppendStart, tween);
			return this;
		}

		public TweenSequence Insert(float time, TweenCore tween)
		{
			TweenArguments.ValidateDuration(time);
			AddTween(time, tween);
			return this;
		}

		public TweenSequence AppendCallback(Action callback)
		{
			AddCallback(_duration, callback);
			return this;
		}

		public TweenSequence InsertCallback(float time, Action callback)
		{
			TweenArguments.ValidateDuration(time);
			AddCallback(time, callback);
			return this;
		}

		public TweenSequence AppendInterval(float duration)
		{
			EnsureCanEdit();
			TweenArguments.ValidateDuration(duration);
			double end = ValidateEnd(_duration, duration);
			_lastAppendStart = _duration;
			SetDuration(end);
			return this;
		}

		protected override void PrepareTween()
		{
			_timeline = new List<Item>(_items.Count);
			_callbackTimeline = new List<Callback>(_callbacks.Count);
			int order = 0;
			CollectItems(_timeline, _callbackTimeline, 0d, ref order);
		}

		protected override void EvaluateTween(float normalizedPosition) => EvaluatePosition(normalizedPosition);

		internal override void EvaluatePosition(double position)
		{
			double time = _orderLimit == int.MaxValue ? position * Duration : _callbackTime;
			while (_appliedCount > 0 && _timeline[_appliedCount - 1].Start > time && !EvaluationCancelled)
			{
				_timeline[--_appliedCount].Tween.RestoreFromSequence();
			}

			while (_appliedCount < _timeline.Count && !EvaluationCancelled)
			{
				Item item = _timeline[_appliedCount];
				if (item.Start > time || (item.Start == time && item.Order >= _orderLimit))
				{
					break;
				}

				if (!item.Tween.HasPrepared)
				{
					if (item.Start != _resumedFrom)
					{
						SamplePrefix(item.Start);
					}

					if (EvaluationCancelled || !item.Tween.PrepareFromSequence())
					{
						return;
					}
				}

				_appliedCount++;
			}

			SamplePrefix(time);
		}

		internal override bool HasDestroyedTarget()
		{
			if (base.HasDestroyedTarget())
			{
				return true;
			}

			foreach (Item item in _items)
			{
				if (item.Tween.HasDestroyedTarget())
				{
					return true;
				}
			}

			return false;
		}

		internal void SetChildrenCompleted(bool completed)
		{
			foreach (Item item in _items)
			{
				item.Tween.SetChildCompletion(completed);
			}
		}

		internal override void SetChildCompletion(bool completed)
		{
			base.SetChildCompletion(completed);
			SetChildrenCompleted(completed);
		}

		protected override void ReleaseTween()
		{
			foreach (Item item in _items)
			{
				item.Tween.KillFromManager();
			}

			_items.Clear();
			_callbacks.Clear();
			_callbackTimeline?.Clear();
			_timeline?.Clear();
		}

		// Plays callbacks passed on the way to activeTime, in either Yoyo direction.
		internal override bool Advance(double activeTime, double position, bool withCallbacks)
		{
			int count = _callbackTimeline?.Count ?? 0;
			if (count == 0)
			{
				return Sample(position);
			}

			if (IsBackwards)
			{
				ResetTimelineCursor(activeTime);
				return Sample(position);
			}

			double duration = Duration;
			int loops = TweenTiming.EffectiveLoops(Duration, Loops);
			int revision = Revision;
			_resumedFrom = null;
			while (true)
			{
				long cycle = _callbackCursor / count;
				if (loops > 0 && cycle >= loops)
				{
					break;
				}

				int index = (int)(_callbackCursor % count);
				bool backward = LoopType == TweenLoopType.Yoyo && (cycle & 1) == 1;
				Callback callback = _callbackTimeline[backward ? count - 1 - index : index];
				if (cycle * duration + (backward ? duration - callback.Time : callback.Time) > activeTime)
				{
					break;
				}

				_callbackCursor++;
				if (!withCallbacks)
				{
					continue;
				}

				// Bring the tweens to the callback's moment first.
				_callbackTime = callback.Time;
				_orderLimit = callback.Order;
				bool sampled;
				try
				{
					sampled = Sample(duration == 0d ? 1d : callback.Time / duration);
				}
				finally
				{
					_orderLimit = int.MaxValue;
				}

				if (!sampled)
				{
					return false;
				}

				try
				{
					callback.Action();
				}
				catch (Exception exception)
				{
					UnityLogger.LogException(exception);
				}

				if (revision != Revision || !CheckTargets())
				{
					return false;
				}

				_resumedFrom = callback.Time;
			}

			bool result = Sample(position);
			_resumedFrom = null;
			return result;
		}

		// Marks every callback before activeTime as passed, so the next ones run from there.
		internal override void ResetTimelineCursor(double activeTime)
		{
			_callbackCursor = 0;
			int count = _callbackTimeline?.Count ?? 0;
			double duration = Duration;
			if (count == 0 || duration == 0d)
			{
				return;
			}

			long cycle = (long)(activeTime / duration);
			int loops = TweenTiming.EffectiveLoops(Duration, Loops);
			if (loops > 0 && cycle >= loops)
			{
				cycle = loops - 1;
			}

			bool backward = LoopType == TweenLoopType.Yoyo && (cycle & 1) == 1;
			double local = activeTime - cycle * duration;
			_callbackCursor = cycle * count;
			foreach (Callback callback in _callbackTimeline)
			{
				if ((backward ? duration - callback.Time : callback.Time) < local)
				{
					_callbackCursor++;
				}
			}
		}

		private void AddCallback(double time, Action callback)
		{
			EnsureCanEdit();
			if (callback == null)
			{
				throw new ArgumentNullException(nameof(callback));
			}

			_callbacks.Add(new Callback(callback, time, _items.Count));
			SetDuration(Math.Max(_duration, time));
		}

		private void SamplePrefix(double time)
		{
			for (int index = 0; index < _appliedCount && !EvaluationCancelled; index++)
			{
				Item item = _timeline[index];
				item.Tween.EvaluateFromSequence(time - item.Start);
			}
		}

		private void CollectItems(List<Item> timeline, List<Callback> callbacks, double offset, ref int order)
		{
			for (int index = 0; index <= _items.Count; index++)
			{
				foreach (Callback callback in _callbacks)
				{
					if (callback.Order == index)
					{
						InsertOrdered(callbacks, new Callback(callback.Action, offset + callback.Time, order));
					}
				}

				if (index == _items.Count)
				{
					break;
				}

				Item item = _items[index];
				double start = offset + item.Start + item.Tween.Delay;
				if (item.Tween is TweenSequence sequence)
				{
					sequence.CollectItems(timeline, callbacks, start, ref order);
				}
				else
				{
					InsertOrdered(timeline, new Item(item.Tween, start, order++));
				}
			}
		}

		private static void InsertOrdered(List<Callback> callbacks, Callback callback)
		{
			int index = callbacks.Count;
			while (index > 0 && callbacks[index - 1].Time > callback.Time)
			{
				index--;
			}

			callbacks.Insert(index, callback);
		}

		private void AddTween(double start, TweenCore tween)
		{
			EnsureCanEdit();
			if (tween == null)
			{
				throw new ArgumentNullException(nameof(tween));
			}

			if (ReferenceEquals(tween, this))
			{
				throw new InvalidOperationException("A sequence cannot contain itself.");
			}

			TweenArguments.ValidateDuration(tween.Duration);
			double end = ValidateEnd(start, tween.Delay + (double)tween.Duration);
			tween.AttachToSequence(this);
			_items.Add(new Item(tween, start));
			SetDuration(Math.Max(_duration, end));
		}

		private static void InsertOrdered(List<Item> timeline, Item item)
		{
			int low = 0;
			int high = timeline.Count;
			while (low < high)
			{
				int middle = low + (high - low) / 2;
				if (timeline[middle].Start <= item.Start)
				{
					low = middle + 1;
				}
				else
				{
					high = middle;
				}
			}

			timeline.Insert(low, item);
		}

		private void SetDuration(double duration)
		{
			_duration = duration;
			float rounded = (float)duration;
			_publicDuration = rounded < duration ? BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rounded) + 1) : rounded;
		}

		private static double ValidateEnd(double start, double length)
		{
			double end = start + length;
			if (end > float.MaxValue || (length > 0d && end == start))
			{
				throw new InvalidOperationException("The sequence duration exceeds timeline precision.");
			}

			return end;
		}

		private void EnsureCanEdit()
		{
			EnsureCanConfigure();
			if (HasPrepared)
			{
				throw new InvalidOperationException("A prepared sequence cannot be edited.");
			}
		}
	}
}
