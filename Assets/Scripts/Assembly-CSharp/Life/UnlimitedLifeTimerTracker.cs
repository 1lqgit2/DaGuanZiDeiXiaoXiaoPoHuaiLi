using TMPro;
using UnityEngine;

namespace Life
{
	public class UnlimitedLifeTimerTracker : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI timeText;

		private void OnEnable()
		{
			EnsureText();
			UpdateText(0);
		}

		private void OnDisable()
		{
		}

		private void UpdateText(int time)
		{
			EnsureText();
			if (timeText != null)
			{
				// 无限体力已关闭；若仍显示则清空
				timeText.text = string.Empty;
			}
		}

		private void EnsureText()
		{
			if (timeText == null)
			{
				timeText = GetComponent<TextMeshProUGUI>();
			}
			if (timeText == null)
			{
				timeText = GetComponentInChildren<TextMeshProUGUI>(true);
			}
		}
	}
}
