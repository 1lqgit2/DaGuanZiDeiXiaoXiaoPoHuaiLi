using System.Collections.Generic;

namespace ABTesting
{
	public static class ControlledKeys
	{
		public static readonly ControlledKey<bool> InterEnabled;

		public static readonly ControlledKey<bool> BundlesEnabled;

		public static readonly ControlledKey<float> InterFrequency;

		public static readonly ControlledKey<bool> InterOnEveryTry;

		public static readonly ControlledKey<bool> RewardedMoreLivesEnabled;

		public static readonly ControlledKey<string> LevelCollection;

		public static readonly ControlledKey<bool> BidfloorEnabled;

		private static readonly HashSet<string> AllKeyNames;

		private static readonly List<string> AllKeyNamesOrdered;

		public static bool IsKnownKey(string key)
		{
			return false;
		}

		public static bool TryValidateValue(string key, string value, out string error)
		{
			error = null;
			return false;
		}

		public static string GetDefaultValue(string controlledKey)
		{
			return null;
		}

		public static IReadOnlyList<string> GetAllKeyNamesOrdered()
		{
			return null;
		}
	}
}
