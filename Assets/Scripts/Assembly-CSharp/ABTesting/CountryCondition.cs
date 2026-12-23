namespace ABTesting
{
	public class CountryCondition : IABCondition
	{
		private readonly string[] _countries;

		public CountryCondition(params string[] countries)
		{
		}

		public bool IsSatisfied()
		{
			return false;
		}
	}
}
