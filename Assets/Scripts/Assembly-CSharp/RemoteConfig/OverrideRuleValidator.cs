using System.Collections.Generic;

namespace RemoteConfig
{
	public static class OverrideRuleValidator
	{
		public static void ValidateOverrides(IReadOnlyList<OverrideRuleDto> overrides, bool throwOnError = true)
		{
		}

		private static void ValidateDimensionList(IReadOnlyList<string> values, string path, bool throwOnError, bool validateSegment = false)
		{
		}

		private static void Report(string message, bool throwOnError)
		{
		}
	}
}
