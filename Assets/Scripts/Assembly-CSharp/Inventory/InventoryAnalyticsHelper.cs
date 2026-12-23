using Inventory.TimedInventory;

namespace Inventory
{
	public static class InventoryAnalyticsHelper
	{
		public static void SendEarnEvent(InventoryPayload payload, InventoryEarnSource source)
		{
		}

		public static void SendEarnEvent(TimedInventoryPayload payload, InventoryEarnSource source)
		{
		}

		public static void SendSpendEvent(InventoryPayload payload, InventorySpendSource source)
		{
		}

		private static string GetItemTypeString(InventoryItemType type)
		{
			return null;
		}

		private static string GetItemTypeString(TimedInventoryItemType type)
		{
			return null;
		}

		private static string GetEarnSourceString(InventoryEarnSource source)
		{
			return null;
		}

		private static string GetSpendSourceString(InventorySpendSource source)
		{
			return null;
		}
	}
}
