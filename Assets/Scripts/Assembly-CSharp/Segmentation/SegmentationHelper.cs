namespace Segmentation
{
	public static class SegmentationHelper
	{
		private const string BlendedToken = "BLDROAS";

		private const string AdToken = "ADROAS";

		private const string IapToken = "IAPROAS";

		public static UserSegment GetSegment()
		{
			return default(UserSegment);
		}

		public static void EvaluateSegment()
		{
		}

		private static UserSegment Decide()
		{
			return default(UserSegment);
		}

		private static UserSegment GetPersistedSegment()
		{
			return default(UserSegment);
		}

		private static UserSegment ResolveFromCampaign(string campaign)
		{
			return default(UserSegment);
		}

		private static bool Contains(string campaign, string token)
		{
			return false;
		}
	}
}
