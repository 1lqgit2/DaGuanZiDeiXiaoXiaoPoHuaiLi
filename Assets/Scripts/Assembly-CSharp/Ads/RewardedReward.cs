namespace Ads
{
	public class RewardedReward
	{
		public readonly RewardedRewardType Type;

		public readonly int Amount;

		public RewardedReward(RewardedRewardType type, int amount)
		{
			this.Type = type;
			this.Amount = amount;
		}
	}
}
