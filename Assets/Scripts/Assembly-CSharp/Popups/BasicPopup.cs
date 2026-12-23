using System.Collections.Generic;
using Service;
using UnityEngine;

namespace Popups
{
	public class BasicPopup : BasePopup
	{
		[SerializeField]
		private FlowButton continueButton;

		[SerializeField]
		private FlowButton closeButton;

		public override void Prepare(Dictionary<string, object> openParameters)
		{
			EnableAuthoredUi();
			Bind(continueButton, OnContinueClicked);
			Bind(closeButton, OnCloseClicked);

			foreach (var fb in GetComponentsInChildren<FlowButton>(true))
			{
				if (fb == null)
				{
					continue;
				}

				string n = fb.gameObject.name;
				if (n.IndexOf("Close", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					Bind(fb, OnCloseClicked);
				}
				else if (n.IndexOf("Continue", System.StringComparison.OrdinalIgnoreCase) >= 0
				         || n.IndexOf("GreenButton", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					Bind(fb, OnContinueClicked);
				}
			}
		}

		private void EnableAuthoredUi()
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				var child = transform.GetChild(i);
				if (child != null)
				{
					child.gameObject.SetActive(true);
				}
			}
		}

		private static void Bind(FlowButton button, UnityEngine.Events.UnityAction action)
		{
			if (button == null)
			{
				return;
			}

			button.Interactable = true;
			button.OnClick.RemoveListener(action);
			button.OnClick.AddListener(action);
		}

		private void OnContinueClicked()
		{
			OnCloseClicked();
		}

		private void OnCloseClicked()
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
