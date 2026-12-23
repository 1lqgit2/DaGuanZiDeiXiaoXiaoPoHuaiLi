using Service;
using UnityEngine;

namespace Gameplay.UI
{
	public class SlidingTextController : ServiceMonoBehaviour
	{
		[SerializeField]
		private GameObject slidingTextPrefab;

		[SerializeField]
		private Transform root;

		private int _currentActiveCount;

		private const int MaxActiveCount = 1;

		public void Play(float viewportY, SlidingTextContentType type)
		{
		}

		private string GetContentText(SlidingTextContentType type)
		{
			return null;
		}
	}
}
