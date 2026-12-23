namespace ABTesting
{
	public class InABCondition : IABCondition
	{
		private readonly string[] _abNames;

		public InABCondition(params string[] abNames)
		{
		}

		public bool IsSatisfied()
		{
			return false;
		}
	}
}
