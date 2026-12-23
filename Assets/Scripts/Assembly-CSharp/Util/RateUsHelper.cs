using System;
using UnityEngine;

namespace Util
{
	public static class RateUsHelper
	{
		private class OnCompleteListenerProxy : AndroidJavaProxy
		{
			private readonly Action<AndroidJavaObject> _onComplete;

			public OnCompleteListenerProxy(Action<AndroidJavaObject> onComplete)
				: base((string)null)
			{
			}

			public void onComplete(AndroidJavaObject task)
			{
			}
		}

		private const int FirstRateUsLevel = 22;

		private const int RateUsLevelInterval = 50;

		public static void TryShowRateUs()
		{
		}

		public static bool ShouldShowRateUs(int level)
		{
			return false;
		}

		public static bool IsRateUsLevel(int level)
		{
			return false;
		}

		private static bool HasSeenRateUsForLevel(int level)
		{
			return false;
		}

		public static void MarkRateUsShown(int level)
		{
		}

		public static void RequestReview()
		{
		}

		private static void RequestAndroidReview()
		{
		}
	}
}
