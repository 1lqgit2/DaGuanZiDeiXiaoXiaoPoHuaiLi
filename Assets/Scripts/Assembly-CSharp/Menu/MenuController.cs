using System.ComponentModel;
using Menu.Page;
using SRDebugger;
using Service;
using UI;
using UnityEngine;

namespace Menu
{
	public class MenuController : ServiceMonoBehaviour
	{
		[SROption]
		[Category("ZDev")]
		public static bool IsAfterWin;

		public static int CoinToCollect;

		[SerializeField]
		private Transform homePageTransform;

		[SerializeField]
		private BasePage[] pages;

		[SerializeField]
		private CoinCollectTarget coinPanelCollectTarget;

		private PageType _currentPageType = PageType.Home;

		private void Start()
		{
			MenuRuntimeFixApplyLocal();

			if (pages != null)
			{
				foreach (var page in pages)
				{
					if (page != null)
					{
						page.Prepare();
					}
				}
			}

			SelectPage(PageType.Home);

			if (homePageTransform != null)
			{
				homePageTransform.gameObject.SetActive(true);
			}
		}

		private static void MenuRuntimeFixApplyLocal()
		{
			// 确保本场景进 Menu 时再跑一遍（AfterSceneLoad 已跑，这里兜底）
			foreach (var canvas in Object.FindObjectsOfType<Canvas>(true))
			{
				if (canvas != null && canvas.GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
				{
					canvas.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
				}
			}
			var tutorial = GameObject.Find("UITutorialCanvas");
			if (tutorial != null) tutorial.SetActive(false);
			// PopupCanvas 保持启用；具体弹窗仍由 PopupController 按需打开
			EnsurePopupCanvasEnabled();
		}

		private static void EnsurePopupCanvasEnabled()
		{
			foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
			{
				if (t == null || t.name != "PopupCanvas" || !t.gameObject.scene.IsValid())
				{
					continue;
				}

				if (!t.gameObject.activeSelf)
				{
					t.gameObject.SetActive(true);
				}

				var canvas = t.GetComponent<Canvas>();
				if (canvas != null)
				{
					canvas.enabled = true;
					if (canvas.transform.localScale == Vector3.zero)
					{
						canvas.transform.localScale = Vector3.one;
					}
				}

				if (t.GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
				{
					t.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
				}

				// 子弹窗默认关闭，避免一进场景就叠在主页上
				for (int i = 0; i < t.childCount; i++)
				{
					var child = t.GetChild(i);
					if (child != null)
					{
						child.gameObject.SetActive(false);
					}
				}
				break;
			}
		}

		private void PlayCoinCollectIfNeeded()
		{
		}

		public void SelectPage(PageType type)
		{
			_currentPageType = type;
			if (pages == null || pages.Length == 0)
			{
				Debug.LogWarning("[MenuController] pages 未绑定");
				return;
			}

			for (int i = 0; i < pages.Length; i++)
			{
				var page = pages[i];
				if (page == null)
				{
					continue;
				}

				bool shouldShow = MatchesPage(page, type) || i == (int)type;
				if (shouldShow)
				{
					page.Prepare();
					page.Show();
				}
				else
				{
					page.Hide();
				}
			}

			var nav = ServiceLocator.Get<Menu.BottomNavigation.BottomNavigationController>();
			if (nav == null)
			{
				nav = Object.FindObjectOfType<Menu.BottomNavigation.BottomNavigationController>();
			}
			nav?.SetSelection((int)type);
		}

		private static bool MatchesPage(BasePage page, PageType type)
		{
			switch (type)
			{
				case PageType.Shop:
					return page is ShopPage;
				case PageType.Home:
					return page is HomePage;
				case PageType.Settings:
					return page is SettingsPage;
				default:
					return false;
			}
		}
	}
}
