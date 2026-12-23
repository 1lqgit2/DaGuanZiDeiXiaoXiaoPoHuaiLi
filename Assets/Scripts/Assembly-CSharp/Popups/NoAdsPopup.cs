using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Popups
{
	public class NoAdsPopup : BasePopup
	{
		[SerializeField]
		private FlowButton closeButton;

		[SerializeField]
		private FlowButton purchaseButton;

		[SerializeField]
		private TextMeshProUGUI priceText;

		private void OnEnable()
		{
		}

		public override void Prepare(Dictionary<string, object> openParameters)
		{
		}

		private void OnPurchaseClicked()
		{
		}

		private void OnCloseClicked()
		{
		}

		private void OnDisable()
		{
		}
	}
}
