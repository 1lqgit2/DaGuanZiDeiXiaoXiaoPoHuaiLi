using System.Collections.Generic;
using Gameplay;
using Scene;
using Service;
using UnityEngine;
using UnityEngine.UI;

namespace Popups
{
	public class ExitPopup : BasePopup
	{
		[SerializeField]
		private FlowButton closeButton;

		[SerializeField]
		private FlowButton quitButton;

		[SerializeField]
		private GameObject[] steps;

		[SerializeField]
		private Sprite[] streakGiftSprites;

		[SerializeField]
		private Image streakGiftImage;

		private int _currentStep;

		public override void Prepare(Dictionary<string, object> openParameters)
		{
			EnableAuthoredUi();
			BindButtons();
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

			if (steps != null && steps.Length > 0)
			{
				for (int i = 0; i < steps.Length; i++)
				{
					if (steps[i] != null)
					{
						steps[i].SetActive(i == 0);
					}
				}
			}
		}

		private void BindButtons()
		{
			if (closeButton != null)
			{
				closeButton.Interactable = true;
				closeButton.OnClick.RemoveListener(OnCloseClick);
				closeButton.OnClick.AddListener(OnCloseClick);
			}

			if (quitButton != null)
			{
				quitButton.Interactable = true;
				quitButton.OnClick.RemoveListener(OnQuitClick);
				quitButton.OnClick.AddListener(OnQuitClick);
			}

			foreach (var fb in GetComponentsInChildren<FlowButton>(true))
			{
				if (fb == null)
				{
					continue;
				}

				string n = fb.gameObject.name;
				if (n.IndexOf("Close", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					fb.Interactable = true;
					fb.OnClick.RemoveListener(OnCloseClick);
					fb.OnClick.AddListener(OnCloseClick);
				}
				else if (n.IndexOf("Quit", System.StringComparison.OrdinalIgnoreCase) >= 0
				         || n.IndexOf("RedButton", System.StringComparison.OrdinalIgnoreCase) >= 0
				         || n.IndexOf("Exit", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					fb.Interactable = true;
					fb.OnClick.RemoveListener(OnQuitClick);
					fb.OnClick.AddListener(OnQuitClick);
				}
			}
		}

		private void OnCloseClick()
		{
			var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			popups?.Close(this);
		}

		private void OnQuitClick()
		{
			var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			popups?.Close(this);
			SceneHandler.LoadScene(SceneType.Menu);
		}

		private bool ShouldShowStep(int step)
		{
			return step == 0;
		}

		private void UpdateVisuals()
		{
		}
	}
}
