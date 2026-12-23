using System;
using System.Collections.Generic;
using Service;
using UnityEngine;

namespace IAP
{
	/// <summary>
	/// 内购 SDK 已移除。保留空壳供场景/枚举引用；真发货走 ShopItemBase 本地加币。
	/// </summary>
	public class IAPManager : ServiceMonoBehaviour
	{
		public Action OnProductsUpdated;

		public static void Init()
		{
		}

		public string GetPriceString(string productId)
		{
			return Shop.ShopItemBase.GetFallbackPrice(IAPItemType.Coin1);
		}

		public string GetPriceString(IAPItemType itemType)
		{
			return Shop.ShopItemBase.GetFallbackPrice(itemType);
		}

		public void StartPurchase(IAPItemType itemType, IAPSource source, Action<IAPResult> onComplete)
		{
			onComplete?.Invoke(IAPResult.Fail);
		}

		public void StartPurchase(string productId, IAPSource source, Action<IAPResult> onComplete)
		{
			onComplete?.Invoke(IAPResult.Fail);
		}

		public void RestorePurchases(Action<bool> onComplete = null)
		{
			onComplete?.Invoke(false);
		}
	}
}
