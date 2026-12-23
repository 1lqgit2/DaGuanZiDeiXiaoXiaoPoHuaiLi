using TMPro;
using UnityEngine;

namespace Shop
{
	public class BundleContentItem : MonoBehaviour
	{
		[SerializeField]
		private BundleContentItemType contentItemType;

		[SerializeField]
		private TextMeshProUGUI itemAmountText;

		public void SetAmount(int amount)
		{
		}

		private static string FormatAmount(BundleContentItemType type, int amount)
		{
			return null;
		}
	}
}
