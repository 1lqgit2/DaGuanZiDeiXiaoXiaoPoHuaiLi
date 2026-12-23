namespace ABTesting
{
	public class CampaignCondition : IABCondition
	{
		private readonly string[] _campaigns;

		public CampaignCondition(params string[] campaigns)
		{
		}

		public bool IsSatisfied()
		{
			return false;
		}
	}
}
