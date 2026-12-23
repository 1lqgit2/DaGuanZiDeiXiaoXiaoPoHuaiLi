using System;
using UnityEngine;

namespace Inventory.TimedInventory
{
	[Serializable]
	public struct TimedInventoryPayload
	{
		[SerializeField]
		private TimedInventoryItemType type;

		[SerializeField]
		private int timeAmount;

		public TimedInventoryItemType Type => default(TimedInventoryItemType);

		public int TimeAmount => 0;

		public TimedInventoryPayload(TimedInventoryItemType type, int timeAmount)
		{
			this.type = default(TimedInventoryItemType);
			this.timeAmount = 0;
		}
	}
}
