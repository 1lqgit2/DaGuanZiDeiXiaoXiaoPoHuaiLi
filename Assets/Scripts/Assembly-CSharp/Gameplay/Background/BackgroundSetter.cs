using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Background
{
	public class BackgroundSetter : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer bgRenderer;

		[SerializeField]
		private List<Sprite> sprites;

		public void Set(int stageIndex, bool isFiller)
		{
		}

		public static int Mod(int value, int modulo)
		{
			return 0;
		}
	}
}
