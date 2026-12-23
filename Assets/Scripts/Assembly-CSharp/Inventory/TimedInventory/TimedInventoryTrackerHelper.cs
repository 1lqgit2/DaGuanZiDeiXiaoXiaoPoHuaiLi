using System;
using System.Collections.Generic;

namespace Inventory.TimedInventory
{
	public static class TimedInventoryTrackerHelper
	{
		private static readonly Dictionary<TimedInventoryItemType, Action<int>> _trackers;

		static TimedInventoryTrackerHelper()
		{
		}

		public static void AddTracker(TimedInventoryItemType itemType, Action<int> listener)
		{
		}

		public static void RemoveTracker(TimedInventoryItemType itemType, Action<int> listener)
		{
		}

		public static void TriggerTrackers(TimedInventoryItemType itemType)
		{
		}
	}
}
