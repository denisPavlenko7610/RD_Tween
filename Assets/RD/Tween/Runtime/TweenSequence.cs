using System;
using System.Collections.Generic;

namespace RD.Tween
{
	public sealed class TweenSequence : TweenCore
	{
		private readonly struct Item
		{
			public readonly TweenCore Tween;
			public readonly double Start;

			public Item(TweenCore tween, double start)
			{
				Tween = tween;
				Start = start;
			}
		}

		private readonly List<Item> _items = new();
		private List<Item> _timeline;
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
			CollectItems(_timeline, 0d);
		}

		protected override void EvaluateTween(float normalizedPosition) => EvaluatePosition(normalizedPosition);

		internal override void EvaluatePosition(double position)
		{
			double time = position * Duration;
			while (_appliedCount > 0 && _timeline[_appliedCount - 1].Start > time && !EvaluationCancelled)
			{
				_timeline[--_appliedCount].Tween.RestoreFromSequence();
			}

			while (_appliedCount < _timeline.Count && !EvaluationCancelled)
			{
				Item item = _timeline[_appliedCount];
				if (item.Start > time)
				{
					break;
				}

				if (!item.Tween.HasPrepared)
				{
					SamplePrefix(item.Start);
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
			_timeline?.Clear();
		}

		private void SamplePrefix(double time)
		{
			for (int index = 0; index < _appliedCount && !EvaluationCancelled; index++)
			{
				Item item = _timeline[index];
				item.Tween.EvaluateFromSequence(time - item.Start);
			}
		}

		private void CollectItems(List<Item> timeline, double offset)
		{
			foreach (Item item in _items)
			{
				double start = offset + item.Start + item.Tween.Delay;
				if (item.Tween is TweenSequence sequence)
				{
					sequence.CollectItems(timeline, start);
				}
				else
				{
					InsertOrdered(timeline, new Item(item.Tween, start));
				}
			}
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
