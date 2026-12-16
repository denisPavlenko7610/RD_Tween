using UnityEngine;

namespace RD.Tween
{
	[DisallowMultipleComponent]
	internal sealed class TweenRunner : MonoBehaviour
	{
		private TweenManager _manager;

		internal void Initialize(TweenManager manager)
		{
			_manager = manager;
		}

		private void Update()
		{
			_manager?.Update(TweenUpdateType.Normal, Time.deltaTime, Time.unscaledDeltaTime);
		}

		private void LateUpdate()
		{
			_manager?.Update(TweenUpdateType.Late, Time.deltaTime, Time.unscaledDeltaTime);
		}

		private void FixedUpdate()
		{
			_manager?.Update(TweenUpdateType.Fixed, Time.fixedDeltaTime, Time.fixedUnscaledDeltaTime);
		}

		private void OnApplicationQuit()
		{
			TweenManager.BeginShutdown();
			_manager?.Dispose();
		}

		private void OnDestroy()
		{
			_manager?.HandleRunnerDestroyed(this);
			_manager = null;
		}
	}
}