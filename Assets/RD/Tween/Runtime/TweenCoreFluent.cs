using System;

namespace RDTween
{
	/// <summary>
	/// Keeps the concrete tween type through a fluent chain, so type-specific options such as
	/// <c>SetEase</c> or <c>Append</c> stay available after <c>SetDelay</c>, <c>OnComplete</c> and friends.
	/// Every method forwards to <see cref="TweenCore"/>; there is no extra behavior.
	/// </summary>
	public abstract class TweenCore<TSelf> : TweenCore where TSelf : TweenCore<TSelf>
	{
		protected TweenCore(object target = null) : base(target)
		{
		}

		private TSelf Self => (TSelf)this;

		public new TSelf SetDelay(float delay) { base.SetDelay(delay); return Self; }

		public new TSelf SetSpeed(float speed) { base.SetSpeed(speed); return Self; }

		public new TSelf SetLoops(int loops, TweenLoopType loopType = TweenLoopType.Restart) { base.SetLoops(loops, loopType); return Self; }

		public new TSelf SetUpdate(TweenUpdateType updateType, bool unscaledTime = false) { base.SetUpdate(updateType, unscaledTime); return Self; }

		public new TSelf SetUpdate(bool unscaledTime) { base.SetUpdate(unscaledTime); return Self; }

		public new TSelf SetTarget(object target) { base.SetTarget(target); return Self; }

		public new TSelf OnStart(Action callback) { base.OnStart(callback); return Self; }

		public new TSelf OnUpdate(Action callback) { base.OnUpdate(callback); return Self; }

		public new TSelf OnComplete(Action callback) { base.OnComplete(callback); return Self; }

		public new TSelf OnLoop(Action callback) { base.OnLoop(callback); return Self; }

		public new TSelf OnRewound(Action callback) { base.OnRewound(callback); return Self; }

		public new TSelf OnKill(Action callback) { base.OnKill(callback); return Self; }

		public new TSelf Play() { base.Play(); return Self; }

		public new TSelf PlayBackwards() { base.PlayBackwards(); return Self; }

		public new TSelf Pause() { base.Pause(); return Self; }

		public new TSelf Resume() { base.Resume(); return Self; }

		public new TSelf Kill(bool complete = false) { base.Kill(complete); return Self; }

		public new TSelf Complete(bool withCallbacks = true) { base.Complete(withCallbacks); return Self; }

		public new TSelf Rewind() { base.Rewind(); return Self; }

		public new TSelf Restart() { base.Restart(); return Self; }

		public new TSelf Goto(float time, bool play = false) { base.Goto(time, play); return Self; }
	}
}
