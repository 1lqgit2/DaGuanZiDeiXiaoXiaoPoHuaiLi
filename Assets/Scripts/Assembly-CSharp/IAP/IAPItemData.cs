using System;
using System.Collections.Generic;
using Inventory;
using Inventory.TimedInventory;

namespace IAP
{
	public enum LocalProductType
	{
		Consumable = 0,
		NonConsumable = 1,
		Subscription = 2
	}

	public class IAPItemData
	{
		public IAPItemType IAPItemType;

		public string ProductId;

		public LocalProductType Type;

		public List<InventoryPayload> Payload;

		public List<TimedInventoryPayload> TimedPayload;

		public Action CustomProcessor;
	}
}
