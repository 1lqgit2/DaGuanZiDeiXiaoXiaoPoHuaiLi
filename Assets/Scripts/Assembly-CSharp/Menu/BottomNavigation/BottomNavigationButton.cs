using Menu;
using Service;
using UnityEngine;

namespace Menu.BottomNavigation
{
	public class BottomNavigationButton : MonoBehaviour
	{
		[SerializeField]
		private PageType pageType;

		[SerializeField]
		private FlowButton button;

		private void Start()
		{
			if (button == null)
			{
				button = GetComponent<FlowButton>();
			}
			if (button == null)
			{
				button = GetComponentInChildren<FlowButton>(true);
			}
			if (button == null)
			{
				Debug.LogWarning($"[BottomNavigationButton] No FlowButton on {name}");
				return;
			}

			button.Interactable = true;
			button.OnClick.RemoveListener(OnClick);
			button.OnClick.AddListener(OnClick);
		}

		private void OnClick()
		{
			var menu = ServiceLocator.Get<MenuController>();
			if (menu == null)
			{
				menu = Object.FindObjectOfType<MenuController>();
			}
			if (menu == null)
			{
				Debug.LogWarning($"[BottomNavigationButton] MenuController missing, page={pageType}");
				return;
			}

			Debug.Log($"[BottomNavigationButton] Select {pageType}");
			menu.SelectPage(pageType);

			var nav = ServiceLocator.Get<BottomNavigationController>();
			if (nav == null)
			{
				nav = Object.FindObjectOfType<BottomNavigationController>();
			}
			nav?.SetSelection((int)pageType);
		}

		private void OnDestroy()
		{
			if (button != null)
			{
				button.OnClick.RemoveListener(OnClick);
			}
		}
	}
}
