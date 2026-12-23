namespace Util
{
	public static class DevicePerformanceClassifier
	{
		private readonly struct DeviceContext
		{
			public readonly string DeviceModel;

			public readonly string DeviceName;

			public readonly string ProcessorType;

			public readonly string GpuName;

			public readonly string OperatingSystem;

			public readonly string DeviceFingerprint;

			public DeviceContext(string deviceModel, string deviceName, string processorType, string gpuName, string operatingSystem, string deviceFingerprint)
			{
				DeviceModel = null;
				DeviceName = null;
				ProcessorType = null;
				GpuName = null;
				OperatingSystem = null;
				DeviceFingerprint = null;
			}
		}

		private const int LowRamThresholdMb = 3072;

		private const int HighRamThresholdMb = 8192;

		private const int LowCpuCoreThreshold = 4;

		private const int HighCpuCoreThreshold = 8;

		private static bool hasCachedTier;

		private static DevicePerformanceTier cachedTier;

		public static DevicePerformanceTier GetTier()
		{
			return default(DevicePerformanceTier);
		}

		public static string GetDebugInfo()
		{
			return null;
		}

		public static void ClearCache()
		{
		}

		private static DeviceContext GetDeviceContext()
		{
			return default(DeviceContext);
		}

		private static DevicePerformanceTier GetTierInternal()
		{
			return default(DevicePerformanceTier);
		}

		private static bool IsEditor()
		{
			return false;
		}

		private static string Normalize(string value)
		{
			return null;
		}

		private static string BuildDeviceFingerprint(string deviceModel, string deviceName, string processorType)
		{
			return null;
		}

		private static bool IsKnownLowEndDevice(string device)
		{
			return false;
		}

		private static bool IsMotoE(string device)
		{
			return false;
		}

		private static bool IsKnownHighEndDevice(string device)
		{
			return false;
		}

		private static bool IsKnownLowEndGpu(string gpuName)
		{
			return false;
		}

		private static bool IsSuspiciousGpuForHighTier(string gpuName)
		{
			return false;
		}
	}
}
