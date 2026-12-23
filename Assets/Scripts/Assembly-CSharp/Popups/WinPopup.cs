using System.Collections;
using System.Collections.Generic;
using Ads;
using TMPro;
using UnityEngine;

namespace Popups
{
	public class WinPopup : BasePopup
	{
		private const float AutoCloseTime = 2.2f;

		[SerializeField]
		private ParticleSystem winParticles;

		[SerializeField]
		private UI.CoinCollectTarget coinTarget;

		[SerializeField]
		private GameObject coinPanel;

		private bool _willSkipMenu;

		private bool _rewardsApplied;

		public override void Prepare(Dictionary<string, object> openParameters)
		{
			_willSkipMenu = false;
			if (openParameters != null && openParameters.TryGetValue("skipMenu", out var skip) && skip is bool b)
			{
				_willSkipMenu = b;
			}

			EnableAuthoredUi();
			ApplyRewardsOnce();
		}

		public override void Open()
		{
			base.Open();
			EnableAuthoredUi();
			if (winParticles != null)
			{
				winParticles.Play();
			}
			StopAllCoroutines();
			StartCoroutine(WinRoutine());
		}

		/// <summary>
		/// 使用场景里已有的 Logo / CoinPanel，不再动态拼布局。
		/// </summary>
		private void EnableAuthoredUi()
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				var child = transform.GetChild(i);
				if (child == null)
				{
					continue;
				}

				// 去掉之前运行时拼出来的假横幅
				if (child.name == "WinBanner")
				{
					child.gameObject.SetActive(false);
					continue;
				}

				child.gameObject.SetActive(true);
			}

			if (coinPanel != null)
			{
				coinPanel.SetActive(true);
			}
		}

		private void ApplyRewardsOnce()
		{
			if (_rewardsApplied)
			{
				return;
			}

			_rewardsApplied = true;
			int coins = PlayerPrefs.GetInt("Coins", 0) + 20;
			PlayerPrefs.SetInt("Coins", coins);
			int level = Mathf.Max(1, PlayerPrefs.GetInt("CurrentLevel", 1));
			PlayerPrefs.SetInt("CurrentLevel", level + 1);
			PlayerPrefs.Save();
			Menu.UI.HomeCoinPanelController.RefreshAll();
		}

		public override void PlayPopupOpenAnimation()
		{
		}

		private IEnumerator WinRoutine()
		{
			yield return new WaitForSeconds(AutoCloseTime);
			var popups = Service.ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			popups?.Close(this);

			// 过关插屏：走抖音广告。平台侧有 15s 启动保护 + 30s 间隔限制，
			// 过早/过频会自动跳过，不会阻塞下面的场景跳转。
			AdHelper.ShowInterstitial(InterShowSource.LevelWin, null);

			if (!_willSkipMenu)
			{
				Scene.SceneHandler.LoadScene(Scene.SceneType.Menu);
			}
			else
			{
				Scene.SceneHandler.LoadScene(Scene.SceneType.Gameplay);
			}
		}
	}
}
