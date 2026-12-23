using System.Collections.Generic;
using Segmentation;

namespace RemoteConfig
{
	public static class OverrideRuleResolver
	{
		public const string AllToken = "all";

		public static bool IsAll(IReadOnlyList<string> values)
		{
			return false;
		}

		public static bool MatchesCountry(IReadOnlyList<string> ruleCountries, string userCountry)
		{
			return false;
		}

		public static bool MatchesSegment(IReadOnlyList<string> ruleSegments, UserSegment userSegment)
		{
			return false;
		}

		public static bool Matches(OverrideRuleDto rule, string country, UserSegment segment)
		{
			return false;
		}

		public static int GetCoarseScore(OverrideRuleDto rule)
		{
			return 0;
		}

		public static bool HaveSameSpecificity(OverrideRuleDto ruleA, OverrideRuleDto ruleB)
		{
			return false;
		}

		public static OverrideResolveResult Resolve(IReadOnlyList<OverrideRuleDto> rules, string country, UserSegment segment, string controlledKey)
		{
			return default(OverrideResolveResult);
		}

		public static List<string> ExpandPreview(OverrideRuleDto rule)
		{
			return null;
		}
	}
}
