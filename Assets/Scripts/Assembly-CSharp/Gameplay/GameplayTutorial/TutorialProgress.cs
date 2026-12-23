using UnityEngine;

namespace Gameplay.GameplayTutorial
{
	public static class TutorialProgress
	{
		private const string IntroKey = "TutorialIntroDone";

		public static bool IsIntroDone()
		{
			return PlayerPrefs.GetInt(IntroKey, 0) == 1;
		}

		public static void SetIntroDone(bool done = true)
		{
			PlayerPrefs.SetInt(IntroKey, done ? 1 : 0);
			PlayerPrefs.Save();
		}

		public static TutorialProgressData Load()
		{
			var data = TutorialProgressData.GetDefault();
			data.tutorialIntroDone = IsIntroDone();
			data.tutorialBlockerDone = PlayerPrefs.GetInt("TutorialBlockerDone", 0) == 1;
			data.tutorialWormholeDone = PlayerPrefs.GetInt("TutorialWormholeDone", 0) == 1;
			data.tutorialStagedLevelDone = PlayerPrefs.GetInt("TutorialStagedLevelDone", 0) == 1;
			data.tutorialHorizontalTableDone = PlayerPrefs.GetInt("TutorialHorizontalTableDone", 0) == 1;
			data.tutorialVerticalTableDone = PlayerPrefs.GetInt("TutorialVerticalTableDone", 0) == 1;
			data.tutorialRotatingTableDone = PlayerPrefs.GetInt("TutorialRotatingTableDone", 0) == 1;
			return data;
		}

		public static void SaveFlag(string key, bool done)
		{
			PlayerPrefs.SetInt(key, done ? 1 : 0);
			PlayerPrefs.Save();
		}
	}
}
