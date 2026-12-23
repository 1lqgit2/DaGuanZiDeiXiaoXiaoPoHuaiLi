using System.Collections.Generic;
using Scene;
using TMPro;
using UnityEngine;
using Popups;
using Service;

namespace Menu.Page
{
	public class HomePage : BasePage
	{
		[SerializeField]
		private List<FlowButton> playButtons;

		[SerializeField]
		private List<TextMeshProUGUI> levelTexts;

		[SerializeField]
		private FlowButton noAdsButton;

		private void Start()
		{
			Prepare();
		}

		public override void Prepare()
		{
			int level = Mathf.Max(1, PlayerPrefs.GetInt("CurrentLevel", 1));

			// 只保留普通 Play；困难档按钮会叠在同位置挡点击
			Transform playRoot = transform.Find("PlayButton");
			if (playRoot != null)
			{
				SetChildActive(playRoot, "GreenButton", true);
				SetChildActive(playRoot, "HardLevelButton", false);
				SetChildActive(playRoot, "SuperHardLevelButton", false);
			}

			if (levelTexts != null)
			{
				foreach (var text in levelTexts)
				{
					if (text != null)
					{
						text.text = $"第{level}关";
						text.ForceMeshUpdate();
					}
				}
			}

			// 兜底：按节点名补全 Level 文案
			var allLabels = GetComponentsInChildren<TextMeshProUGUI>(true);
			foreach (var label in allLabels)
			{
				if (label == null)
				{
					continue;
				}

				if (label.gameObject.name == "LevelText")
				{
					label.text = $"第{level}关";
					label.ForceMeshUpdate();
				}
			}

			// 场景里 Play 文案若被清空，补回可见字
			foreach (var label in allLabels)
			{
				if (label == null || label.gameObject.name != "PlayText")
				{
					continue;
				}
				if (string.IsNullOrWhiteSpace(label.text))
				{
					label.text = "开始";
				}
				label.ForceMeshUpdate();
			}

			if (playButtons != null)
			{
				foreach (var btn in playButtons)
				{
					if (btn == null)
					{
						continue;
					}
					btn.Interactable = true;
					btn.OnClick.RemoveListener(OnPlayClicked);
					btn.OnClick.AddListener(OnPlayClicked);
				}
			}

			// 去广告内购已移除：隐藏入口
			if (noAdsButton != null)
			{
				noAdsButton.gameObject.SetActive(false);
			}
			HideNamed(transform, "NoAdsMenuIcon");
			HideNamed(transform.root, "NoAdsPopup");
			HideNamed(transform.root, "NoAds");
			HideNamed(transform.root, "NoAdsIcon");
		}

		private static void HideNamed(Transform root, string name)
		{
			if (root == null)
			{
				return;
			}

			var all = root.GetComponentsInChildren<Transform>(true);
			foreach (var t in all)
			{
				if (t != null && t.name == name)
				{
					t.gameObject.SetActive(false);
				}
			}
		}

		private static void SetChildActive(Transform parent, string childName, bool active)
		{
			var child = parent.Find(childName);
			if (child != null)
			{
				child.gameObject.SetActive(active);
			}
		}

		private void OnPlayClicked()
		{
			Debug.Log("[HomePage] Play clicked -> Prelevel");
			Life.LifeHelper.Init();
			var helper = Life.LifeHelper.Instance;
			helper?.Check();

			if (helper == null || !helper.HasLife())
			{
				var popupsEmpty = ServiceLocator.Get<PopupController>()
				                  ?? Object.FindObjectOfType<PopupController>(true);
				popupsEmpty?.Open(PopupType.MoreLives);
				return;
			}

			var popups = ServiceLocator.Get<PopupController>()
			             ?? Object.FindObjectOfType<PopupController>(true);
			if (popups != null)
			{
				popups.Open(PopupType.Prelevel);
			}
			else
			{
				helper.LoseLife();
				SceneHandler.LoadScene(SceneType.Gameplay);
			}
		}

		private void OnDestroy()
		{
			if (playButtons == null)
			{
				return;
			}
			foreach (var btn in playButtons)
			{
				if (btn != null)
				{
					btn.OnClick.RemoveListener(OnPlayClicked);
				}
			}
		}
	}
}
