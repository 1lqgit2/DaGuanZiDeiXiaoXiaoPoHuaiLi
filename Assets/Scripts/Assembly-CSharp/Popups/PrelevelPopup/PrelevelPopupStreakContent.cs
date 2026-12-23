using System.Collections.Generic;
using Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Popups.PrelevelPopup
{
	public class PrelevelPopupStreakContent : PrelevelPopupContentBase
	{
		[SerializeField]
		private TextMeshProUGUI headerText;

		[SerializeField]
		private FlowButton playButton;

		[SerializeField]
		private FlowButton closeButton;

		[SerializeField]
		private FlowButton infoButton;

		[SerializeField]
		private List<PrelevelBoosterSelectButton> boosterButtons;

		[SerializeField]
		private Sprite[] streakGiftSprites;

		[SerializeField]
		private Image streakGiftImage;

		[SerializeField]
		private TextMeshProUGUI streakStatusText;

		[SerializeField]
		private Image streakStatusFiller;

		[SerializeField]
		private TextMeshProUGUI playButtonText;

		[SerializeField]
		private GameObject lockedStreakPanel;

		[SerializeField]
		private TextMeshProUGUI lockText;

		[SerializeField]
		private RectTransform streakPanel;

		[SerializeField]
		private Animator infoTooltipAnimator;

		private PrelevelPopup _masterPopup;

		private bool _tooltipOpen;

		private int _lastTooltipCloseFrame;

		public override void Prepare(PrelevelPopup popup, int level, PrelevelPopupType type, int currentStreak, int maxStreak)
		{
		}

		private void Update()
		{
		}

		private void PlayClicked()
		{
		}

		private void InfoClicked()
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
