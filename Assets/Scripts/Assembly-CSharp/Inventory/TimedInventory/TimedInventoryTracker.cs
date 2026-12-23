using TMPro;
using UnityEngine;

namespace Inventory.TimedInventory
{
	public class TimedInventoryTracker : MonoBehaviour
	{
		[SerializeField]
		private TimedInventoryItemType trackedType;

		[SerializeField]
		private TextMeshProUGUI trackText;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnAmountUpdated(int amount)
		{
		}
	}
}
