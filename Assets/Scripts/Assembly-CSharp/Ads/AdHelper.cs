using System;
using UnityEngine;
//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
namespace Ads
{
	/// <summary>
	/// 游戏侧广告统一入口。
	/// 底层已切换为抖音小游戏 TTSDK（AdManager -> TikTokPlatform），
	/// 其他平台 SDK（AppLovin MAX / AudienceNetwork / Adjust / Firebase）已全部移除。
	/// 保留原有方法签名，游戏内所有广告调用都从此类走，方便统一控制。
	/// </summary>
	public class AdHelper
	{
		public static void Init(Action onInitializeComplete)
		{
			// AdManager 通过 [RuntimeInitializeOnLoadMethod] 自动创建，这里只做兜底，
			// 保证任何调用顺序下实例都存在。
			AdManager.EnsureInstance();
			onInitializeComplete?.Invoke();
		}

		public static void InitializeAdWaterfalls()
		{
			// 抖音平台无瀑布流概念，保留空实现以兼容旧调用。
		}

		/// <summary>
		/// 插屏广告：调用抖音插屏。广告本身有 15s 启动保护与 30s 间隔限制，
		/// 频繁调用只会静默跳过，不影响游戏流程。
		/// </summary>
		public static void ShowInterstitial(InterShowSource source, Action<AdShowResult> onComplete)
		{
#if UNITY_EDITOR
			// 编辑器下 TTSDK 为 mock，不真正展示广告
			Debug.Log($"[AdHelper] 编辑器跳过插屏广告: {source}");
			onComplete?.Invoke(AdShowResult.Skipped);
#else
			var mgr = AdManager.Instance;
			if (mgr == null)
			{
				Debug.LogWarning($"[AdHelper] AdManager 未就绪，跳过插屏广告: {source}");
				onComplete?.Invoke(AdShowResult.Skipped);
				return;
			}

			mgr.ShowInterstitialAd();
			onComplete?.Invoke(AdShowResult.Success);
#endif
		}

		/// <summary>
		/// 激励视频广告：调用抖音激励视频，只有完整看完（onSuccess）才回调 Success，
		/// 玩家跳过或加载失败时回调 Failed，由调用方决定是否发奖。
		/// </summary>
		public static void ShowRewarded(RewardedShowSource source, RewardedReward reward, Action<AdShowResult> onComplete)
		{
#if UNITY_EDITOR
			// 编辑器下没有真实广告，直接发奖以便测试游戏流程
			Debug.Log($"[AdHelper] 编辑器模拟看完激励视频: {source}");
			onComplete?.Invoke(AdShowResult.Success);
#else
			var mgr = AdManager.Instance;
			if (mgr == null)
			{
				Debug.LogWarning($"[AdHelper] AdManager 未就绪，激励视频失败: {source}");
				onComplete?.Invoke(AdShowResult.Failed);
				return;
			}

			mgr.ShowRewardedVideoAd(
				() => onComplete?.Invoke(AdShowResult.Success),
				(string err) =>
				{
					Debug.LogWarning($"[AdHelper] 抖音激励视频未完成: {err}");
					onComplete?.Invoke(AdShowResult.Failed);
				});
#endif
		}
	}
}
