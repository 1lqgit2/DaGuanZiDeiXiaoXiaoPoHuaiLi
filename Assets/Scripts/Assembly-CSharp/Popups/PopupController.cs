using System.Collections.Generic;
using Service;
using UnityEngine;
using UnityEngine.UI;

namespace Popups
{
	public class PopupController : ServiceMonoBehaviour
	{
		[SerializeField]
		private GameObject tint;

		[SerializeField]
		private BasePopup winPopup;

		[SerializeField]
		private BasePopup egoPopup;

		[SerializeField]
		private BasePopup purchaseSuccessPopup;

		[SerializeField]
		private BasePopup purchaseFailedPopup;

		[SerializeField]
		private BasePopup purchaseCancelledPopup;

		[SerializeField]
		private BasePopup moreLivesPopup;

		[SerializeField]
		private BasePopup levelExitPopup;

		[SerializeField]
		private BasePopup shopPopup;

		[SerializeField]
		private BasePopup noAdsPopup;

		[SerializeField]
		private BasePopup prelevelPopup;

		[SerializeField]
		private BasePopup prelevelBoosterBuyPopup;

		private readonly Stack<(PopupType type, BasePopup popup)> _openPopups = new Stack<(PopupType, BasePopup)>();

		private const int CloseFrameBuffer = 1;

		private int _lastCloseFrame;

		private Image _tintImage;

		private void Awake()
		{
			if (tint != null)
			{
				_tintImage = tint.GetComponent<Image>();
			}

			EnsurePopupCanvasActive();
			WireMissingPopupsByName();
			CloseAllPopupsVisualOnly();
		}

		/// <summary>
		/// 按子节点名字补齐未绑定的弹窗引用（Ego/Win/Exit 等同级）。
		/// </summary>
		private void WireMissingPopupsByName()
		{
			BasePopup[] all;
			try
			{
				all = GetComponentsInChildren<BasePopup>(true);
			}
			catch
			{
				return;
			}

			foreach (var p in all)
			{
				if (p == null)
				{
					continue;
				}

				string n = p.gameObject.name;
				if (winPopup == null && n == "WinPopup") winPopup = p;
				else if (egoPopup == null && n == "EgoPopup") egoPopup = p;
				else if (purchaseSuccessPopup == null && n == "PurchaseSuccessPopup") purchaseSuccessPopup = p;
				else if (purchaseFailedPopup == null && n == "PurchaseFailedPopup") purchaseFailedPopup = p;
				else if (purchaseCancelledPopup == null && n == "PurchaseCancelledPopup") purchaseCancelledPopup = p;
				else if (moreLivesPopup == null && n == "MoreLivesPopup") moreLivesPopup = p;
				else if (levelExitPopup == null && (n == "ExitPopup" || n == "LevelExitPopup")) levelExitPopup = p;
				else if (shopPopup == null && n == "ShopPopup") shopPopup = p;
				else if (noAdsPopup == null && n == "NoAdsPopup") noAdsPopup = p;
				else if (prelevelPopup == null && n == "PrelevelPopup") prelevelPopup = p;
				else if (prelevelBoosterBuyPopup == null && n == "PrelevelBoosterBuyPopup") prelevelBoosterBuyPopup = p;
			}

			if (tint == null)
			{
				var t = transform.Find("Tint");
				if (t != null)
				{
					tint = t.gameObject;
					_tintImage = tint.GetComponent<Image>();
				}
			}
		}

		private void CloseAllPopupsVisualOnly()
		{
			void CloseOne(BasePopup p)
			{
				if (p != null && p.gameObject.activeSelf)
				{
					p.gameObject.SetActive(false);
				}
			}

			CloseOne(winPopup);
			CloseOne(egoPopup);
			CloseOne(purchaseSuccessPopup);
			CloseOne(purchaseFailedPopup);
			CloseOne(purchaseCancelledPopup);
			CloseOne(moreLivesPopup);
			CloseOne(levelExitPopup);
			CloseOne(shopPopup);
			CloseOne(noAdsPopup);
			CloseOne(prelevelPopup);
			CloseOne(prelevelBoosterBuyPopup);
			if (tint != null)
			{
				tint.SetActive(false);
			}
		}

		private void OnEnable()
		{
		}

		private float GetTintAlpha(PopupType type)
		{
			return 0.65f;
		}

		public void Open(PopupType type, Dictionary<string, object> openParameters = null)
		{
			var popup = ResolvePopup(type);
			if (popup == null)
			{
				Debug.LogWarning($"[PopupController] Popup not assigned: {type}");
				return;
			}

			EnsurePopupCanvasActive();
			ActivateHierarchy(popup.transform);
			popup.Prepare(openParameters);
			Show((type, popup));
			_openPopups.Push((type, popup));
			Debug.Log($"[PopupController] Opened {type} on {popup.gameObject.name}, active={popup.gameObject.activeInHierarchy}");
		}

		public void Close(BasePopup popup)
		{
			if (popup == null)
			{
				return;
			}

			Hide(popup);
			_lastCloseFrame = Time.frameCount;

			// 清理栈顶匹配项
			if (_openPopups.Count > 0 && _openPopups.Peek().popup == popup)
			{
				_openPopups.Pop();
			}

			if (_openPopups.Count == 0)
			{
				SetTintVisible(false);
			}
		}

		private void Show((PopupType type, BasePopup popup) item)
		{
			SetTintVisible(true, GetTintAlpha(item.type));
			SetOverlappingHudVisible(false);
			item.popup.Open();
		}

		private void Hide(BasePopup popup)
		{
			popup.Close();
			if (_openPopups.Count <= 1)
			{
				SetOverlappingHudVisible(true);
			}
		}

		private static void SetOverlappingHudVisible(bool visible)
		{
			foreach (var t in Object.FindObjectsOfType<Transform>(true))
			{
				if (t == null) continue;
				if (t.name == "Balls" || t.name == "BallSign")
				{
					// 只动 Gameplay HUD，不要误伤弹窗内节点
					if (t.GetComponentInParent<BasePopup>() != null) continue;
					t.gameObject.SetActive(visible);
				}
			}
		}

		public bool AreThereOpenPopups()
		{
			return _openPopups.Count > 0;
		}

		private BasePopup ResolvePopup(PopupType type)
		{
			switch (type)
			{
				case PopupType.Win: return winPopup;
				case PopupType.Ego: return egoPopup;
				case PopupType.PurchaseSuccess: return purchaseSuccessPopup;
				case PopupType.PurchaseFailed: return purchaseFailedPopup;
				case PopupType.MoreLives: return moreLivesPopup;
				case PopupType.PurchaseCancelled: return purchaseCancelledPopup;
				case PopupType.LevelExit: return levelExitPopup;
				case PopupType.Shop: return shopPopup;
				case PopupType.NoAds: return noAdsPopup;
				case PopupType.Prelevel: return prelevelPopup;
				case PopupType.PrelevelBoosterBuy: return prelevelBoosterBuyPopup;
				default: return null;
			}
		}

		private void EnsurePopupCanvasActive()
		{
			var canvas = GameObject.Find("PopupCanvas");
			if (canvas == null)
			{
				var all = Resources.FindObjectsOfTypeAll<Transform>();
				foreach (var t in all)
				{
					if (t != null && t.name == "PopupCanvas" && t.gameObject.scene.IsValid())
					{
						canvas = t.gameObject;
						break;
					}
				}
			}
			if (canvas != null)
			{
				ActivateHierarchy(canvas.transform);
				var c = canvas.GetComponent<Canvas>();
				if (c != null)
				{
					if (c.transform.localScale == Vector3.zero)
					{
						c.transform.localScale = Vector3.one;
					}
					c.enabled = true;
					if (c.renderMode == RenderMode.ScreenSpaceCamera && c.worldCamera == null)
					{
						c.worldCamera = Camera.main;
					}
					if (canvas.GetComponent<GraphicRaycaster>() == null)
					{
						canvas.AddComponent<GraphicRaycaster>();
					}
				}
			}
		}

		private static void ActivateHierarchy(Transform leaf)
		{
			if (leaf == null)
			{
				return;
			}
			var stack = new List<Transform>();
			var t = leaf;
			while (t != null)
			{
				stack.Add(t);
				t = t.parent;
			}
			for (int i = stack.Count - 1; i >= 0; i--)
			{
				if (!stack[i].gameObject.activeSelf)
				{
					stack[i].gameObject.SetActive(true);
				}
			}
		}

		private void SetTintVisible(bool visible, float alpha = 0.65f)
		{
			if (tint == null)
			{
				return;
			}
			tint.SetActive(visible);
			if (_tintImage != null && visible)
			{
				var c = _tintImage.color;
				c.a = alpha;
				_tintImage.color = c;
			}
		}
	}
}
