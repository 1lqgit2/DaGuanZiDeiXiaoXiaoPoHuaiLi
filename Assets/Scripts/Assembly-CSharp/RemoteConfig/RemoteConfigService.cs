using System.Collections.Generic;
using ABTesting;
using Segmentation;

namespace RemoteConfig
{
	public static class RemoteConfigService
	{
		private const string BundledResourcePath = "RemoteConfig/config";

		private const string CacheFileName = "config.json";

		private static RemoteConfigData _activeConfig;

		private static List<ABDefinition> _experiments;

		private static ConfigSource _activeSource;

		public static bool IsInitialized { get; private set; }

		public static ConfigSource ActiveSource => default(ConfigSource);

		public static int ActiveVersion => 0;

		public static string GetCachePath()
		{
			return null;
		}

		public static void InitializeLocal()
		{
		}

		public static void Activate(RemoteConfigData config, ConfigSource source)
		{
		}

		public static void SaveToCache(RemoteConfigData config)
		{
		}

		public static RemoteConfigData LoadBundled()
		{
			return null;
		}

		public static RemoteConfigData LoadCached()
		{
			return null;
		}

		public static RemoteConfigData Deserialize(string json)
		{
			return null;
		}

		public static string GetDefaultValue(string controlledKey)
		{
			return null;
		}

		public static string GetOverrideValue(string country, UserSegment segment, string controlledKey)
		{
			return null;
		}

		public static List<ABDefinition> GetExperiments()
		{
			return null;
		}
	}
}
