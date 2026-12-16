namespace RD.Tween
{
	internal sealed class DelayTween : TweenCore
	{
		public override float Duration => 0f;

		protected override void PrepareTween() { }

		protected override void EvaluateTween(float normalizedPosition) { }
	}
}
