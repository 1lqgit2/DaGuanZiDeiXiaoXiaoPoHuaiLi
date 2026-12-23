using System;
using System.Collections.Generic;
using IAP;
using UnityEngine;

namespace Shop
{
	public class ShopSection : MonoBehaviour
	{
		[SerializeField]
		private ShopSectionType sectionType;

		[SerializeField]
		private List<ShopItemBase> items;

		[SerializeField]
		private GameObject header;

		public void Init(IAPSource source, Action onPurchaseSuccess)
		{
			gameObject.SetActive(ShouldShowSection());
			if (header != null)
			{
				header.SetActive(true);
			}
			if (items == null)
			{
				return;
			}
			foreach (var item in items)
			{
				item?.Init(source != default ? source : IAPSource.ShopPage, onPurchaseSuccess, null);
			}
		}

		public bool ShouldShowSection()
		{
			return true;
		}

		public void SetHeaderActive(bool active)
		{
			if (header != null)
			{
				header.SetActive(active);
			}
		}
	}
}
