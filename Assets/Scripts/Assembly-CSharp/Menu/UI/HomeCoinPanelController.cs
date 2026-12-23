using Inventory;
using Menu;
using Popups;
using Service;
using TMPro;
using UnityEngine;

namespace Menu.UI
{
	public class HomeCoinPanelController : MonoBehaviour
	{
		[SerializeField]
		private FlowButton button;

		[SerializeField]
		private TextMeshProUGUI amountText;

		private float _refreshAccum;

		private void OnEnable()
		{
			Wire();
			Refresh();
		}

		private void Start()
		{
			Wire();
			Refresh();
			MenuRuntimeFix.FixCommonUiIcons();
		}

		private void Update()
		{
			_refreshAccum += Time.unscaledDeltaTime;
			if (_refreshAccum < 0.5f)
			{
				return;
			}

			_refreshAccum = 0f;
			Refresh();
		}

		private void Wire()
		{
			if (button == null)
			{
				button = GetComponent<FlowButton>();
			}
			if (button == null)
			{
				button = GetComponentInChildren<FlowButton>(true);
			}
			if (amountText == null)
			{
				amountText = GetComponentInChildren<TextMeshProUGUI>(true);
			}
			if (button != null)
			{
				button.Interactable = true;
				button.OnClick.RemoveListener(OnButtonClick);
				button.OnClick.AddListener(OnButtonClick);
			}
		}

		public void Refresh()
		{
			if (amountText == null)
			{
				amountText = GetComponentInChildren<TextMeshProUGUI>(true);
			}
			if (amountText != null)
			{
				amountText.text = PlayerPrefs.GetInt("Coins", 0).ToString();
				amountText.ForceMeshUpdate(true);
			}
		}

		/// <summary>购买/消费后刷新所有金币与库存文案。</summary>
		public static void RefreshAll()
		{
			var panels = Object.FindObjectsOfType<HomeCoinPanelController>(true);
			foreach (var p in panels)
			{
				p?.Refresh();
			}

			var trackers = Object.FindObjectsOfType<InventoryTracker>(true);
			foreach (var t in trackers)
			{
				t?.Refresh();
			}
		}

		private void OnButtonClick()
		{
			Debug.Log("[HomeCoinPanel] Plus clicked -> Shop");
			var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			if (popups != null)
			{
				popups.Open(PopupType.Shop);
				return;
			}

			var menu = ServiceLocator.Get<MenuController>() ?? Object.FindObjectOfType<MenuController>();
			menu?.SelectPage(PageType.Shop);
		}

		private void OnDestroy()
		{
			if (button != null)
			{
				button.OnClick.RemoveListener(OnButtonClick);
			}
		}
	}
}
