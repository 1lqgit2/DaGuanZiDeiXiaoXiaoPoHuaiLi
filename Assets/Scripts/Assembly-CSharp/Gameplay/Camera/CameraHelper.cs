using Service;
using UnityEngine;

namespace Gameplay.Camera
{
	public class CameraHelper : ServiceMonoBehaviour
	{
		public UnityEngine.Camera mainCamera;

		public float GetHorizontalFOV()
		{
			return 0f;
		}

		public Vector3 GetPointFromPointToCamera(Vector3 point, float distance)
		{
			return default(Vector3);
		}
	}
}
