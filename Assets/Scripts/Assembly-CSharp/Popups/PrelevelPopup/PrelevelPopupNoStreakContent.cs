using System.Collections.Generic;
using Gameplay;
using TMPro;
using UnityEngine;

namespace Popups.PrelevelPopup
{
	public class PrelevelPopupNoStreakContent : PrelevelPopupContentBase
	{
		[SerializeField]
		private TextMeshProUGUI headerText;

		[SerializeField]
		private FlowButton playButton;

		[SerializeField]
		private FlowButton closeButton;

		[SerializeField]
		private List<PrelevelBoosterSelectButton> boosterButtons;

		[SerializeField]
		private TextMeshProUGUI playButtonText;

		[SerializeField]
		private GameObject selectBoosterText;

		private PrelevelPopup _masterPopup;

		public override void Prepare(PrelevelPopup popup, int level, PrelevelPopupType type, int currentStreak, int maxStreak)
		{
		}

		private void PlayClicked()
		{
		}

		private void CloseClicked()
		{
		}

		public override List<PrelevelBoosterType> GetSelectedBoosters()
		{
			return null;
		}
	}
}
