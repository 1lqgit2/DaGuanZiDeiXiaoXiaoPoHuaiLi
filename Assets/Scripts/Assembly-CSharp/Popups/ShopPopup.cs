using System.Collections.Generic;
using IAP;
using Service;
using Shop;
using UnityEngine;

namespace Popups
{
	public class ShopPopup : BasePopup
	{
		public const string SourceKey = "source";

		[SerializeField]
		private GameObject basicItemPrefab;

		[SerializeField]
		private Transform contentRoot;

		[SerializeField]
		private FlowButton closeButton;

		[SerializeField]
		private List<ShopSection> sections;

		private IAPSource _source;

		public override void Prepare(Dictionary<string, object> openParameters)
		{
			if (openParameters != null && openParameters.TryGetValue(SourceKey, out var src) && src is IAPSource iap)
			{
				_source = iap;
			}

			if (contentRoot != null)
			{
				contentRoot.gameObject.SetActive(true);
			}

			foreach (var t in GetComponentsInChildren<Transform>(true))
			{
				if (t != null && (t.name == "BundleSection" || t.name == "StarterSection"))
				{
					t.gameObject.SetActive(false);
				}
			}

			Menu.MenuRuntimeFix.SanitizeShopDecor();
			Menu.MenuRuntimeFix.RestoreShopPurchaseButtons();

			var items = GetComponentsInChildren<ShopItemBase>(true);
			foreach (var item in items)
			{
				item?.Init(_source != default ? _source : IAPSource.ShopPage, null, null);
			}

			Menu.MenuRuntimeFix.FixNavAndHudIcons();
			Menu.MenuRuntimeFix.FixShopPrices();

			if (closeButton != null)
			{
				closeButton.Interactable = true;
				closeButton.OnClick.RemoveListener(OnCloseClick);
				closeButton.OnClick.AddListener(OnCloseClick);
			}
		}

		private void ReprepareWithSameSource()
		{
			Prepare(null);
		}

		public override void PlayPopupOpenAnimation()
		{
		}

		private void OnCloseClick()
		{
			var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			if (popups != null)
			{
				popups.Close(this);
			}
			else
			{
				Close();
			}
		}
	}
}
