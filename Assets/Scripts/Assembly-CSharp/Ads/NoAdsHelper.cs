using System;

namespace Ads
{
	/// <summary>
	/// 去广告内购已移除；永久视为无广告权益，不显示购买入口。
	/// </summary>
	public static class NoAdsHelper
	{
		public static Action OnNoAdsChanged;

		public static void EnableNoAds()
		{
		}

		public static bool HasNoAds()
		{
			return true;
		}

		public static bool ShouldShowButton()
		{
			return false;
		}
	}
}
