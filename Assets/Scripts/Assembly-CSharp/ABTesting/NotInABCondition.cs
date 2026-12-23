namespace ABTesting
{
	public class NotInABCondition : IABCondition
	{
		private readonly string[] _abNames;

		public NotInABCondition(params string[] abNames)
		{
		}

		public bool IsSatisfied()
		{
			return false;
		}
	}
}
