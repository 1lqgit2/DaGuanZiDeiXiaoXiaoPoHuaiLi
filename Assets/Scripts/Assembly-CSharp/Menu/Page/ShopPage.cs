using System.Collections;
using Menu.UI;
using Shop;
using UnityEngine;

namespace Menu.Page
{
	public class ShopPage : BasePage
	{
		[SerializeField]
		private Transform contentRoot;

		[SerializeField]
		private System.Collections.Generic.List<ShopSection> sections;

		public override void Prepare()
		{
			gameObject.SetActive(true);
			if (contentRoot != null)
			{
				contentRoot.gameObject.SetActive(true);
			}

			HideNonCoinSections();
			MenuRuntimeFix.SanitizeShopDecor();
			MenuRuntimeFix.RestoreShopPurchaseButtons();
			RefreshShopItems();
			MenuRuntimeFix.FixNavAndHudIcons();
			MenuRuntimeFix.FixShopPrices();

			StopAllCoroutines();
			StartCoroutine(RefreshNextFrame());
		}

		private IEnumerator RefreshNextFrame()
		{
			yield return null;
			MenuRuntimeFix.SanitizeShopDecor();
			MenuRuntimeFix.RestoreShopPurchaseButtons();
			RefreshShopItems();
			MenuRuntimeFix.FixShopPrices();
		}

		private void RefreshShopItems()
		{
			var items = GetComponentsInChildren<ShopItemBase>(true);
			foreach (var item in items)
			{
				if (item != null)
				{
					item.Init(IAP.IAPSource.ShopPage, OnPurchaseSuccess, null);
				}
			}
		}

		private void HideNonCoinSections()
		{
			var transforms = GetComponentsInChildren<Transform>(true);
			foreach (var t in transforms)
			{
				if (t == null)
				{
					continue;
				}

				string n = t.name;
				if (n == "BundleSection" || n == "StarterSection")
				{
					t.gameObject.SetActive(false);
				}
			}
		}

		private void OnPurchaseSuccess()
		{
			Menu.UI.HomeCoinPanelController.RefreshAll();
		}
	}
}
