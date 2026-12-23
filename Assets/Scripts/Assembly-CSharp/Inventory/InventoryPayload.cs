using System;
using UnityEngine;

namespace Inventory
{
	[Serializable]
	public struct InventoryPayload
	{
		[SerializeField]
		private InventoryItemType type;

		[SerializeField]
		private int amount;

		public InventoryItemType Type => default(InventoryItemType);

		public int Amount => 0;

		public InventoryPayload(InventoryItemType type, int amount)
		{
			this.type = default(InventoryItemType);
			this.amount = 0;
		}
	}
}
