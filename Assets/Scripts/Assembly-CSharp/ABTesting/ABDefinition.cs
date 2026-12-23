using System.Collections.Generic;

namespace ABTesting
{
	public class ABDefinition
	{
		public string Name;

		public List<string> ControlledKeyNames;

		public List<ABVariantDefinition> Variants;

		public List<IABCondition> Conditions;

		public float ParticipationPercentage;

		public ABDefinition(string name, List<string> controlledKeys, float participationPercentage, List<ABVariantDefinition> variants, List<IABCondition> conditions = null)
		{
		}

		public bool Controls(string key)
		{
			return false;
		}

		public bool AreConditionsMet()
		{
			return false;
		}
	}
}
