using System.Collections.Generic;

namespace ABTesting
{
	public class ABVariantDefinition
	{
		public int VariantID;

		public float Ratio;

		public Dictionary<string, string> Values;

		public ABVariantDefinition(int variantID, float ratio, Dictionary<string, string> values)
		{
		}

		public string GetValue(string key)
		{
			return null;
		}
	}
}
