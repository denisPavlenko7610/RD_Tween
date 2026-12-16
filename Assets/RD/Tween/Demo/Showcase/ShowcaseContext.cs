using UnityEngine;
using UnityEngine.UIElements;

namespace RD.Tween.Examples
{
	/// <summary>Shared scene objects that pages need: the camera, the UI panel and a root for 3D content.</summary>
	internal sealed class ShowcaseContext
	{
		public ShowcaseContext(MonoBehaviour host, Camera camera, Transform worldRoot)
		{
			Host = host;
			Camera = camera;
			WorldRoot = worldRoot;
		}

		public MonoBehaviour Host { get; }

		public Camera Camera { get; }

		public Transform WorldRoot { get; }

		public IPanel Panel { get; set; }

		/// <summary>Converts a world position to panel coordinates, or returns false when it is behind the camera.</summary>
		public bool TryWorldToPanel(Vector3 world, out Vector2 panelPosition)
		{
			panelPosition = default;
			if (Panel == null || Camera == null)
			{
				return false;
			}

			Vector3 viewport = Camera.WorldToViewportPoint(world);
			if (viewport.z <= 0f)
			{
				return false;
			}

			panelPosition = RuntimePanelUtils.CameraTransformWorldToPanel(Panel, world, Camera);
			return true;
		}
	}
}
