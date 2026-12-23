using System;
using System.Collections.Generic;

namespace Inventory
{
	public static class InventoryTrackerHelper
	{
		private static readonly Dictionary<InventoryItemType, Action<int>> _trackers;

		static InventoryTrackerHelper()
		{
		}

		public static void AddTracker(InventoryItemType itemType, Action<int> listener)
		{
		}

		public static void RemoveTracker(InventoryItemType itemType, Action<int> listener)
		{
		}

		public static void RemoveAllTrackers()
		{
		}

		public static void TriggerTrackers(InventoryItemType itemType)
		{
		}
	}
}
