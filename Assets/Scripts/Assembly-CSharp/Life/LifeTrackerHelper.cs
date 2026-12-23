using System;

namespace Life
{
	public static class LifeTrackerHelper
	{
		public static Action<int> OnLifeCountChanged;

		public static Action<int> OnLifeTimerChanged;

		public static void AddLifeCountTracker(Action<int> listener)
		{
			OnLifeCountChanged -= listener;
			OnLifeCountChanged += listener;
		}

		public static void RemoveLifeCountTracker(Action<int> listener)
		{
			OnLifeCountChanged -= listener;
		}

		public static void AddLifeTimerTracker(Action<int> listener)
		{
			OnLifeTimerChanged -= listener;
			OnLifeTimerChanged += listener;
		}

		public static void RemoveLifeTimerTracker(Action<int> listener)
		{
			OnLifeTimerChanged -= listener;
		}

		public static void TriggerLifeCountTrackers()
		{
			int count = LifeHelper.Instance != null
				? LifeHelper.Instance.GetCurrentLifeCount()
				: UnityEngine.PlayerPrefs.GetInt("Lives", LifeHelper.MaxLifeCount);
			OnLifeCountChanged?.Invoke(count);
		}

		public static void TriggerLifeTimerTrackers()
		{
			int seconds = 0;
			if (LifeHelper.Instance != null)
			{
				seconds = LifeHelper.Instance.GetSecondsUntilNextLife();
			}

			OnLifeTimerChanged?.Invoke(seconds);
		}
	}
}
