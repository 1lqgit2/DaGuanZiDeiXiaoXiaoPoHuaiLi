using System.Collections.Generic;
using Ads;
using Life;
using Menu.UI;
using Service;
using TMPro;
using UnityEngine;

namespace Popups
{
	public class MoreLivesPopup : BasePopup
	{
		[SerializeField]
		private GameObject rewardedContent;

		[SerializeField]
		private GameObject noRewardedContent;

		[SerializeField]
		private FlowButton[] coinRefillButtons;

		[SerializeField]
		private FlowButton[] adRefillButtons;

		[SerializeField]
		private FlowButton[] closeButtons;

		[SerializeField]
		private TextMeshProUGUI[] refillPriceTexts;

		private const int RefillPrice = 900;

		public override void Prepare(Dictionary<string, object> openParameters)
		{
			LifeHelper.Init();
			LifeHelper.Instance?.Check();

			if (rewardedContent != null)
			{
				rewardedContent.SetActive(true);
			}
			if (noRewardedContent != null)
			{
				noRewardedContent.SetActive(false);
			}

			if (refillPriceTexts != null)
			{
				foreach (var t in refillPriceTexts)
				{
					if (t != null) t.text = RefillPrice.ToString();
				}
			}

			BindButtons(coinRefillButtons, CoinRefillClicked);
			BindButtons(adRefillButtons, AdRefillClicked);
			BindButtons(closeButtons, CloseClicked);

			// 打开时立刻刷心与倒计时
			LifeTrackerHelper.TriggerLifeCountTrackers();
			LifeTrackerHelper.TriggerLifeTimerTrackers();
			HomeCoinPanelController.RefreshAll();
		}

		private static void BindButtons(FlowButton[] buttons, UnityEngine.Events.UnityAction action)
		{
			if (buttons == null) return;
			foreach (var b in buttons)
			{
				if (b == null) continue;
				b.Interactable = true;
				b.OnClick.RemoveListener(action);
				b.OnClick.AddListener(action);
			}
		}

		private void CoinRefillClicked()
		{
			int coins = PlayerPrefs.GetInt("Coins", 0);
			if (coins < RefillPrice)
			{
				Debug.Log("[MoreLives] Not enough coins, open Shop");
				var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
				popups?.Close(this);
				popups?.Open(PopupType.Shop);
				return;
			}

			PlayerPrefs.SetInt("Coins", coins - RefillPrice);
			PlayerPrefs.Save();
			LifeHelper.Instance?.FullLife();
			HomeCoinPanelController.RefreshAll();
			Debug.Log("[MoreLives] Refilled with coins -> full lives");
			CloseClicked();
		}

		private void AdRefillClicked()
		{
			// 看完抖音激励视频才补体力；跳过/失败不补（编辑器下直接补以便测试）
			AdHelper.ShowRewarded(
				RewardedShowSource.MoreLives,
				new RewardedReward(RewardedRewardType.MoreLives, 1),
				result =>
				{
					if (result != AdShowResult.Success)
					{
						return;
					}

					LifeHelper.Instance?.AddLife(1);
					HomeCoinPanelController.RefreshAll();
					Debug.Log("[MoreLives] 抖音激励视频完成，+1 体力");
					CloseClicked();
				});
		}

		private void CloseClicked()
		{
			HomeCoinPanelController.RefreshAll();
			LifeTrackerHelper.TriggerLifeCountTrackers();
			LifeTrackerHelper.TriggerLifeTimerTrackers();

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
