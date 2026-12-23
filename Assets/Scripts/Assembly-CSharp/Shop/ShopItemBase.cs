using System;
using IAP;
using TMPro;
using UnityEngine;

namespace Shop
{
	public abstract class ShopItemBase : MonoBehaviour
	{
		[SerializeField]
		protected IAPItemType iapType;

		[SerializeField]
		protected FlowButton purchaseButton;

		[SerializeField]
		protected TextMeshProUGUI priceText;

		protected IAPItemData ItemData;

		protected IAPSource Source;

		protected Action OnPurchaseSuccess;

		protected Action OnPurchaseFail;

		private void OnEnable()
		{
			Prepare();
		}

		public virtual void Init(IAPSource source, Action onPurchaseSuccess, Action onPurchaseFail)
		{
			Source = source;
			OnPurchaseSuccess = onPurchaseSuccess;
			OnPurchaseFail = onPurchaseFail;
			Prepare();
			EnsurePurchaseButton();
			if (purchaseButton != null)
			{
				purchaseButton.Interactable = true;
				purchaseButton.OnClick.RemoveListener(Purchase);
				purchaseButton.OnClick.AddListener(Purchase);
			}
		}

		public void RefreshDisplay()
		{
			Prepare();
		}

		protected virtual void Prepare()
		{
			EnsurePriceText();
			SetPriceString(GetFallbackPrice(iapType));
		}

		public virtual void SetPriceString(string priceString)
		{
			EnsurePriceText();
			if (priceText == null)
			{
				return;
			}

			if (string.IsNullOrEmpty(priceString) || priceString == "---" || priceString == "--")
			{
				priceString = GetFallbackPrice(iapType);
			}

			priceText.text = priceString;
			priceText.ForceMeshUpdate(true);
		}

		protected void EnsurePriceText()
		{
			if (priceText != null)
			{
				return;
			}

			var tmps = GetComponentsInChildren<TextMeshProUGUI>(true);
			foreach (var tmp in tmps)
			{
				if (tmp != null && tmp.gameObject.name == "PriceText")
				{
					priceText = tmp;
					return;
				}
			}
		}

		protected void EnsurePurchaseButton()
		{
			if (purchaseButton != null)
			{
				return;
			}

			purchaseButton = GetComponentInChildren<FlowButton>(true);
		}

		protected static bool IsUnderNamed(Transform t, string namePart)
		{
			while (t != null)
			{
				if (t.name.IndexOf(namePart, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}

				t = t.parent;
			}

			return false;
		}

		public static string GetFallbackPrice(IAPItemType type)
		{
			switch (type)
			{
				case IAPItemType.Coin1: return "0,99$";
				case IAPItemType.Coin2: return "1,99$";
				case IAPItemType.Coin3: return "4,99$";
				case IAPItemType.Coin4: return "9,99$";
				case IAPItemType.Coin5: return "19,99$";
				case IAPItemType.Coin6: return "49,99$";
				case IAPItemType.StarterPack: return "2,99$";
				case IAPItemType.Bundle1: return "4,99$";
				case IAPItemType.Bundle2: return "9,99$";
				case IAPItemType.Bundle3: return "19,99$";
				case IAPItemType.NoAds: return "4,99$";
				case IAPItemType.FailOffer: return "9,99$";
				default: return "0,99$";
			}
		}

		protected static int GetCoinAmount(IAPItemType type)
		{
			switch (type)
			{
				case IAPItemType.Coin1: return 1000;
				case IAPItemType.Coin2: return 5000;
				case IAPItemType.Coin3: return 10000;
				case IAPItemType.Coin4: return 25000;
				case IAPItemType.Coin5: return 50000;
				case IAPItemType.Coin6: return 100000;
				default: return 1000;
			}
		}

		protected virtual void Purchase()
		{
			// 暂时：点购买直接加币，不走任何内购 SDK
			int amount = GetCoinAmount(iapType);
			if (iapType < IAPItemType.Coin1 || iapType > IAPItemType.Coin6)
			{
				Debug.Log($"[ShopItem] Skip non-coin purchase stub: {iapType}");
				OnPurchaseFail?.Invoke();
				return;
			}

			int coins = PlayerPrefs.GetInt("Coins", 0) + amount;
			PlayerPrefs.SetInt("Coins", coins);
			PlayerPrefs.Save();
			Debug.Log($"[ShopItem] Local grant {iapType}, +{amount}, total={coins}");
			Menu.UI.HomeCoinPanelController.RefreshAll();
			OnPurchaseSuccess?.Invoke();
		}

		private void OnDisable()
		{
			if (purchaseButton != null)
			{
				purchaseButton.OnClick.RemoveListener(Purchase);
			}
		}
	}
}
