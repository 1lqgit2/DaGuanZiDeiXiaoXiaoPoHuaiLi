using Segmentation;

namespace ABTesting
{
	public class SegmentCondition : IABCondition
	{
		private readonly UserSegment[] _segments;

		public SegmentCondition(params UserSegment[] segments)
		{
		}

		public bool IsSatisfied()
		{
			return false;
		}
	}
}
