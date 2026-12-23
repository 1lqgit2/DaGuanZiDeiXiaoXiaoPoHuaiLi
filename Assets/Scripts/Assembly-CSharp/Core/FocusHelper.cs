using UnityEngine;

namespace Core
{
	public class FocusHelper : MonoBehaviour
	{
		private bool _hasFocus;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Bootstrap()
		{
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}

		private void OnApplicationPause(bool pauseStatus)
		{
		}

		private void HandleFocusChange(bool hasFocus)
		{
		}
	}
}
