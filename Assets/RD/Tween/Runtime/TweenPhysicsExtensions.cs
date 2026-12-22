#if RD_TWEEN_PHYSICS || RD_TWEEN_PHYSICS2D
using UnityEngine;

namespace RDTween
{
	// Uses MovePosition and MoveRotation. Add SetUpdate(TweenUpdateType.Fixed) to step with physics.
	public static class TweenPhysicsExtensions
	{
#if RD_TWEEN_PHYSICS
		public static PropertyTween<Vector3> MoveTo(this Rigidbody body, Vector3 target, float duration)
		{
			TweenArguments.Require(body);

			return TweenManager.Default.To(
				body,
				static state => ((Rigidbody)state).position,
				static (state, value) => ((Rigidbody)state).MovePosition(value),
				target,
				duration,
				TweenValues.Vector3
			);
		}

		public static PropertyTween<Quaternion> RotateTo(this Rigidbody body, Quaternion target, float duration)
		{
			TweenArguments.Require(body);

			return TweenManager.Default.To(
				body,
				static state => ((Rigidbody)state).rotation,
				static (state, value) => ((Rigidbody)state).MoveRotation(value),
				target,
				duration,
				TweenValues.Quaternion
			);
		}
#endif
#if RD_TWEEN_PHYSICS2D
		public static PropertyTween<Vector2> MoveTo(this Rigidbody2D body, Vector2 target, float duration)
		{
			TweenArguments.Require(body);

			return TweenManager.Default.To(
				body,
				static state => ((Rigidbody2D)state).position,
				static (state, value) => ((Rigidbody2D)state).MovePosition(value),
				target,
				duration,
				TweenValues.Vector2
			);
		}

		// Degrees, keeping full turns.
		public static PropertyTween<float> RotateTo(this Rigidbody2D body, float angle, float duration)
		{
			TweenArguments.Require(body);

			return TweenManager.Default.To(
				body,
				static state => ((Rigidbody2D)state).rotation,
				static (state, value) => ((Rigidbody2D)state).MoveRotation(value),
				angle,
				duration,
				TweenValues.Float
			);
		}
#endif
	}
}
#endif
