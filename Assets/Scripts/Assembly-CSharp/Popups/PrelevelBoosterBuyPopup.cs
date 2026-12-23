using System.Collections.Generic;
using Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Popups
{
	public class PrelevelBoosterBuyPopup : BasePopup
	{
		[SerializeField]
		private FlowButton closeButton;

		[SerializeField]
		private FlowButton buyButton;

		[SerializeField]
		private Image boosterIcon;

		[SerializeField]
		private TextMeshProUGUI boosterCountText;

		[SerializeField]
		private TextMeshProUGUI priceText;

		[SerializeField]
		private TextMeshProUGUI headerText;

		[SerializeField]
		private Sprite[] boosterIconSprites;

		private PrelevelBoosterType _boosterToBuy;

		private static Dictionary<PrelevelBoosterType, (string title, int count, int coinPrice)> _map;

		public override void Prepare(Dictionary<string, object> openParameters)
		{
		}

		private void OnBuyClicked()
		{
		}
	}
}
