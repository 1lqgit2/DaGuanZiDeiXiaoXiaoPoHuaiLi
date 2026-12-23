using System.Collections.Generic;
using Scene;
using Service;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Popups.PrelevelPopup
{
	public class PrelevelPopup : BasePopup
	{
		[SerializeField]
		private PrelevelPopupType type;

		[SerializeField]
		private PrelevelPopupStreakContent[] streakContents;

		[SerializeField]
		private PrelevelPopupNoStreakContent[] noStreakContents;

		private PrelevelPopupContentBase _activeStreakContent;

		public override void Prepare(Dictionary<string, object> openParameters)
		{
			int level = Mathf.Max(1, PlayerPrefs.GetInt("CurrentLevel", 1));
			foreach (var tmp in GetComponentsInChildren<TextMeshProUGUI>(true))
			{
				if (tmp == null) continue;
				string n = tmp.gameObject.name;
				if (n.IndexOf("Level", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
				    n.IndexOf("Title", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					tmp.text = $"第{level}关";
				}
			}

			BindButtons();
		}

		private void BindButtons()
		{
			foreach (var fb in GetComponentsInChildren<FlowButton>(true))
			{
				if (fb == null) continue;
				string n = fb.gameObject.name.ToLowerInvariant();
				fb.Interactable = true;
				fb.OnClick.RemoveAllListeners();
				if (n.Contains("close") || n.Contains("exit") || n == "x" || n.Contains("front") && n.Contains("close"))
				{
					fb.OnClick.AddListener(CloseClicked);
				}
				else if (n.Contains("play") || n.Contains("green"))
				{
					fb.OnClick.AddListener(PlayClicked);
				}
			}
		}

		public void PlayClicked()
		{
			Life.LifeHelper.Init();
			var helper = Life.LifeHelper.Instance;
			if (helper == null || !helper.HasLife())
			{
				var popupsEmpty = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
				popupsEmpty?.Close(this);
				popupsEmpty?.Open(PopupType.MoreLives);
				return;
			}

			helper.LoseLife();
			var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			popups?.Close(this);
			SceneHandler.LoadScene(SceneType.Gameplay);
		}

		public void CloseClicked()
		{
			var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			popups?.Close(this);
		}
	}
}
