using TMPro;
using UnityEngine;

namespace Life
{
	public class LifeTimerTracker : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI timeText;

		private void OnEnable()
		{
			EnsureText();
			LifeTrackerHelper.AddLifeTimerTracker(UpdateText);
			int sec = LifeHelper.Instance != null ? LifeHelper.Instance.GetSecondsUntilNextLife() : 0;
			UpdateText(sec);
		}

		private void OnDisable()
		{
			LifeTrackerHelper.RemoveLifeTimerTracker(UpdateText);
		}

		private void UpdateText(int time)
		{
			EnsureText();
			if (timeText == null)
			{
				return;
			}

			int lives = LifeHelper.Instance != null
				? LifeHelper.Instance.GetCurrentLifeCount()
				: PlayerPrefs.GetInt("Lives", LifeHelper.MaxLifeCount);

			if (lives >= LifeHelper.MaxLifeCount)
			{
				timeText.text = "已满";
			}
			else
			{
				timeText.text = LifeHelper.FormatTimer(time);
			}

			timeText.ForceMeshUpdate(true);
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
