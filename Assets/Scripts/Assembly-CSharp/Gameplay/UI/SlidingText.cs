using System;
using TMPro;
using UnityEngine;

namespace Gameplay.UI
{
	public class SlidingText : MonoBehaviour
	{
		[SerializeField]
		private RectTransform rectTransform;

		[SerializeField]
		private TextMeshProUGUI text;

		public void Play(float startY, string textStr, Action onComplete)
		{
		}
	}
}
