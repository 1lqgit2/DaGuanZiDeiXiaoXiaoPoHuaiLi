namespace Gameplay
{
	public static class StreakHelper
	{
		public static bool StreakEnabled;

		public const int StreakUnlockLevel = 51;

		public const int MaxStreak = 3;

		private static int _cachedStreakCountForGameplay;

		public static void OnGameplayLevelStarted(int levelIndex)
		{
		}

		public static int GetStreakCount()
		{
			return 0;
		}

		public static bool IsUnlocked()
		{
			return false;
		}

		public static void OnLevelWon(int completedLevelIndex, int activeStreakCount)
		{
		}

		public static void OnLevelLostOrAbandoned()
		{
		}

		public static bool ShouldShowPrelevelTutorial(int level)
		{
			return false;
		}

		public static void MarkPrelevelTutorialDone()
		{
		}

		public static int GetStreakCountForAnalytics()
		{
			return 0;
		}
	}
}
