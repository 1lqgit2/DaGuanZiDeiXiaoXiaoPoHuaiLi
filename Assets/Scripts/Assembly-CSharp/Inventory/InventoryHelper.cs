using System.Collections.Generic;

namespace Inventory
{
	public static class InventoryHelper
	{
		private static Dictionary<InventoryItemType, int> _delayDict;

		static InventoryHelper()
		{
		}

		public static int GetAmount(InventoryItemType itemType)
		{
			return 0;
		}

		private static void SetAmount(InventoryItemType itemType, int amount)
		{
		}

		public static void AddAmount(InventoryPayload payload, bool delayed, InventoryEarnSource source)
		{
		}

		public static bool TrySpend(InventoryPayload payload, InventorySpendSource source)
		{
			return false;
		}

		private static void AddDelayedAmount(InventoryPayload payload)
		{
		}

		public static int GetDelayedAmount(InventoryItemType itemType)
		{
			return 0;
		}

		public static void ReduceDelayedAmount(InventoryPayload payload)
		{
		}

		public static void ResetDelays()
		{
		}
	}
}
