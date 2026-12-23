namespace ABTesting
{
	public static class ControlledKeyHelper
	{
		public static bool GetBool(ControlledKey<bool> key)
		{
			return false;
		}

		public static float GetFloat(ControlledKey<float> key)
		{
			return 0f;
		}

		public static int GetInt(ControlledKey<int> key)
		{
			return 0;
		}

		public static string GetString(ControlledKey<string> key)
		{
			return null;
		}

		public static string GetValue(string controlledKey)
		{
			return null;
		}

		private static bool TryParseBool(string raw, bool fallback, string keyName)
		{
			return false;
		}

		private static float TryParseFloat(string raw, float fallback, string keyName)
		{
			return 0f;
		}

		private static int TryParseInt(string raw, int fallback, string keyName)
		{
			return 0;
		}
	}
}
