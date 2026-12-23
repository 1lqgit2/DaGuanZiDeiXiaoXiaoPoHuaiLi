using TMPro;
using UnityEngine;

namespace Inventory
{
	public class InventoryTracker : MonoBehaviour
	{
		[SerializeField]
		private InventoryItemType trackedType;

		[SerializeField]
		private TextMeshProUGUI trackText;

		private float _refreshAccum;

		private void OnEnable()
		{
			Refresh();
		}

		private void Update()
		{
			_refreshAccum += Time.unscaledDeltaTime;
			if (_refreshAccum < 0.5f)
			{
				return;
			}

			_refreshAccum = 0f;
			Refresh();
		}

		private void OnDisable()
		{
		}

		public void Refresh()
		{
			EnsureText();
			if (trackText == null)
			{
				return;
			}

			int amount = 0;
			if (trackedType == InventoryItemType.Coin)
			{
				amount = PlayerPrefs.GetInt("Coins", 0);
			}

			trackText.text = amount.ToString();
			trackText.ForceMeshUpdate(true);
		}

		private void OnAmountUpdated(int amount)
		{
			EnsureText();
			if (trackText != null)
			{
				trackText.text = amount.ToString();
				trackText.ForceMeshUpdate(true);
			}
		}

		private void EnsureText()
		{
			if (trackText == null)
			{
				trackText = GetComponent<TextMeshProUGUI>();
			}
			if (trackText == null)
			{
				trackText = GetComponentInChildren<TextMeshProUGUI>(true);
			}
		}
	}
}
