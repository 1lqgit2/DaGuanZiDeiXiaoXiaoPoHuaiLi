using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Shop
{
	public class Bundle3Item : ShopItemBase
	{
		[SerializeField]
		private TextMeshProUGUI bundleNameText;

		[SerializeField]
		private RectTransform coinSlotTransform;

		[SerializeField]
		private RectTransform item1Transform;

		[SerializeField]
		private RectTransform item2Transform;

		[SerializeField]
		private List<BundleContentMapItem> contentPrefabMap;

		private List<GameObject> _createdContentItems;

		protected override void Prepare()
		{
		}

		private void PrepareContent()
		{
		}
	}
}
