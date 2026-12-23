using System.Collections.Generic;
using Segmentation;

namespace RemoteConfig
{
	public static class AbSimulator
	{
		public struct Context
		{
			public string Country;

			public UserSegment Segment;

			public string Campaign;

			public bool IsNewUser;

			public HashSet<string> EnrolledAbNames;
		}

		public struct ValueChance
		{
			public string Value;

			public float Probability;
		}

		public static bool IsEligible(ExperimentDto experiment, Context context)
		{
			return false;
		}

		public static bool IsConditionSatisfied(ConditionDto condition, Context context)
		{
			return false;
		}

		public static List<string> GetEligibleExperimentNames(RemoteConfigData config, Context context)
		{
			return null;
		}

		public static string GetBaseValue(RemoteConfigData config, string key, Context context)
		{
			return null;
		}

		public static List<ValueChance> GetValueDistribution(RemoteConfigData config, string key, Context context)
		{
			return null;
		}

		private static float ApplyExperiment(ExperimentDto experiment, string key, float incomingMass, Dictionary<string, float> distribution)
		{
			return 0f;
		}

		private static void Add(Dictionary<string, float> distribution, string value, float mass)
		{
		}
	}
}
