using System.Collections.Generic;
using Ads;
using Gameplay;
using Popups;
using Service;
using SRDebugger;
using Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Popups.EndGameOffer
{
	public class EgoPopup : BasePopup
	{
		[SROption]
		public static bool FailOfferEnabled;

		[SerializeField]
		private RectTransform contentTransform;

		[SerializeField]
		private FlowButton closeButton;

		[SerializeField]
		private FlowButton[] egoButtons;

		[SerializeField]
		private FlowButton rewardedEgoButton;

		[SerializeField]
		private RectTransform coinPanelTransform;

		[SerializeField]
		private TextMeshProUGUI[] egoPriceTexts;

		[SerializeField]
		private List<RectTransform> contents;

		[SerializeField]
		private Sprite[] streakGiftSprites;

		[SerializeField]
		private Image streakGiftImage;

		[SerializeField]
		private ShopItemBase failOffer;

		[SerializeField]
		private GameObject noRewardedParent;

		[SerializeField]
		private GameObject rewardedParent;

		private int _currentContentIndex;

		private const int EgoPrice = 900;

		private const int EgoMoveRewardCount = 5;

		private const int RewardedEgoMoveRewardCount = 3;

		public override void Prepare(Dictionary<string, object> openParameters)
		{
			// 启用场景里做好的结构（不改坐标/尺寸）
			EnableAuthoredStructure();

			if (egoPriceTexts != null)
			{
				foreach (var t in egoPriceTexts)
				{
					if (t != null)
					{
						t.text = EgoPrice.ToString();
					}
				}
			}

			// Contents 下同级页：默认用 AddBalls（加球继续），关掉 StreakWarning
			ShowSingleContent(1);

			// FailOffer 同级面板：默认关（资源损坏）；不改布局
			if (failOffer != null)
			{
				failOffer.gameObject.SetActive(FailOfferEnabled);
			}
			else
			{
				SetChildActiveByName(transform, "FailOffer", FailOfferEnabled);
			}

			bool showRewarded = ShouldShowRewardedEgo();
			if (rewardedParent != null)
			{
				rewardedParent.SetActive(showRewarded);
			}
			else
			{
				SetChildActiveByName(transform, "EgoRewarded", showRewarded);
			}

			if (noRewardedParent != null)
			{
				noRewardedParent.SetActive(!showRewarded);
			}
			else
			{
				SetChildActiveByName(transform, "OnlyEgo", !showRewarded);
			}

			FixBrokenMaterialsOnly();
			Bind(closeButton, OnCloseClicked);
			Bind(rewardedEgoButton, OnRewardedEgoClicked);
			if (egoButtons != null)
			{
				foreach (var b in egoButtons)
				{
					Bind(b, OnEgoClicked);
				}
			}

			// 兜底：按名字绑按钮
			BindButtonsByName();
		}

		/// <summary>
		/// 把 Content / Border / CloseButton / CoinPanel 等场景节点启用起来。
		/// </summary>
		private void EnableAuthoredStructure()
		{
			SetChildActiveByName(transform, "CoinPanel", true);
			SetChildActiveByName(transform, "Content", true);

			var content = FindChild(transform, "Content");
			if (content == null)
			{
				return;
			}

			SetChildActiveByName(content, "BG", true);
			SetChildActiveByName(content, "Border", true);
			SetChildActiveByName(content, "CloseButton", true);
			SetChildActiveByName(content, "Contents", true);

			var border = FindChild(content, "Border");
			if (border != null)
			{
				for (int i = 0; i < border.childCount; i++)
				{
					var child = border.GetChild(i);
					if (child != null)
					{
						child.gameObject.SetActive(true);
					}
				}
			}

			var contentsRoot = FindChild(content, "Contents");
			if (contentsRoot != null)
			{
				contentsRoot.gameObject.SetActive(true);
			}
		}

		private void ShowSingleContent(int index)
		{
			if (contents != null && contents.Count > 0)
			{
				index = Mathf.Clamp(index, 0, contents.Count - 1);
				_currentContentIndex = index;
				for (int i = 0; i < contents.Count; i++)
				{
					if (contents[i] != null)
					{
						contents[i].gameObject.SetActive(i == index);
					}
				}
				return;
			}

			// 未绑定时按名字切换 Contents 下同级页
			var contentsRoot = FindChild(transform, "Contents");
			if (contentsRoot == null)
			{
				return;
			}

			for (int i = 0; i < contentsRoot.childCount; i++)
			{
				var page = contentsRoot.GetChild(i);
				if (page == null)
				{
					continue;
				}

				bool on = page.name == "AddBalls";
				page.gameObject.SetActive(on);
			}
		}

		private void BindButtonsByName()
		{
			foreach (var fb in GetComponentsInChildren<FlowButton>(true))
			{
				if (fb == null)
				{
					continue;
				}

				string n = fb.gameObject.name;
				string path = GetPath(fb.transform);
				if (n.IndexOf("Close", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					Bind(fb, OnCloseClicked);
				}
				else if (path.IndexOf("EgoRewarded", System.StringComparison.OrdinalIgnoreCase) >= 0
				         && n.IndexOf("Pink", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					Bind(fb, OnRewardedEgoClicked);
				}
				else if (n.IndexOf("EgoButton", System.StringComparison.OrdinalIgnoreCase) >= 0
				         || n.IndexOf("Ego", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					if (path.IndexOf("Pink", System.StringComparison.OrdinalIgnoreCase) >= 0)
					{
						continue;
					}
					Bind(fb, OnEgoClicked);
				}
			}
		}

		private void FixBrokenMaterialsOnly()
		{
			foreach (var img in GetComponentsInChildren<Image>(true))
			{
				if (img == null || img.material == null)
				{
					continue;
				}

				string n = img.material.name;
				if (n.Contains("Shine") || n.Contains("CircularCutout") || n.Contains("Arnold"))
				{
					img.material = null;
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

		private static bool ShouldShowRewardedEgo()
		{
			return true;
		}

		private static Transform FindChild(Transform root, string name)
		{
			if (root == null)
			{
				return null;
			}

			for (int i = 0; i < root.childCount; i++)
			{
				var c = root.GetChild(i);
				if (c != null && c.name == name)
				{
					return c;
				}
			}

			foreach (var t in root.GetComponentsInChildren<Transform>(true))
			{
				if (t != null && t.name == name)
				{
					return t;
				}
			}

			return null;
		}

		private static void SetChildActiveByName(Transform root, string name, bool active)
		{
			var t = FindChild(root, name);
			if (t != null)
			{
				t.gameObject.SetActive(active);
			}
		}

		private static string GetPath(Transform t)
		{
			string path = t.name;
			while (t.parent != null)
			{
				t = t.parent;
				path = t.name + "/" + path;
			}
			return path;
		}

		public override void PlayPopupOpenAnimation()
		{
		}

		private void SetContentItemAnchors(float duration)
		{
		}

		private void OnCloseClicked()
		{
			var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			popups?.Close(this);
			var gc = ServiceLocator.Get<GameController>() ?? Object.FindObjectOfType<GameController>();
			gc?.OnEgoRejected();
		}

		private void OnEgoClicked()
		{
			int coins = PlayerPrefs.GetInt("Coins", 0);
			if (coins < EgoPrice)
			{
				Debug.Log("[EgoPopup] Not enough coins");
				var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
				popups?.Close(this);
				popups?.Open(PopupType.Shop);
				return;
			}

			PlayerPrefs.SetInt("Coins", coins - EgoPrice);
			PlayerPrefs.Save();
			Menu.UI.HomeCoinPanelController.RefreshAll();
			FinishWithMoves(EgoMoveRewardCount);
		}

		private void OnRewardedEgoClicked()
		{
			// 看完抖音激励视频才加步数；跳过/失败不发奖（编辑器下直接发奖以便测试）
			AdHelper.ShowRewarded(
				RewardedShowSource.RewardedEgo,
				new RewardedReward(RewardedRewardType.InLevelMoves, RewardedEgoMoveRewardCount),
				result =>
				{
					if (result == AdShowResult.Success)
					{
						FinishWithMoves(RewardedEgoMoveRewardCount);
					}
				});
		}

		private void FinishWithMoves(int moves)
		{
			var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			popups?.Close(this);
			var gc = ServiceLocator.Get<GameController>() ?? Object.FindObjectOfType<GameController>();
			gc?.OnEgoBought(moves);
		}
	}
}
