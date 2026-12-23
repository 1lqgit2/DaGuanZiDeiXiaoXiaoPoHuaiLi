using TMPro;
using UnityEngine;

namespace Life
{
	public class LifeCountTracker : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI countText;

		private void OnEnable()
		{
			EnsureText();
			LifeTrackerHelper.AddLifeCountTracker(UpdateText);
			UpdateText(LifeHelper.Instance != null
				? LifeHelper.Instance.GetCurrentLifeCount()
				: PlayerPrefs.GetInt("Lives", LifeHelper.MaxLifeCount));
		}

		private void OnDisable()
		{
			LifeTrackerHelper.RemoveLifeCountTracker(UpdateText);
		}

		private void UpdateText(int count)
		{
			EnsureText();
			if (countText != null)
			{
				countText.text = count.ToString();
				countText.ForceMeshUpdate(true);
			}
		}

		private void EnsureText()
		{
			if (countText == null)
			{
				countText = GetComponent<TextMeshProUGUI>();
			}
			if (countText == null)
			{
				countText = GetComponentInChildren<TextMeshProUGUI>(true);
			}
		}
	}
}
