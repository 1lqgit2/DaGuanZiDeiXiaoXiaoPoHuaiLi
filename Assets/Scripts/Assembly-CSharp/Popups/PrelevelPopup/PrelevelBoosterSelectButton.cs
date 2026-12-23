using Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Popups.PrelevelPopup
{
	public class PrelevelBoosterSelectButton : MonoBehaviour
	{
		private enum State
		{
			Locked = 0,
			NoneRemaining = 1,
			Unselected = 2,
			Selected = 3,
			FreeUnselected = 4
		}

		public PrelevelBoosterType type;

		[SerializeField]
		private GameObject unselectedBG;

		[SerializeField]
		private GameObject selectedBG;

		[SerializeField]
		private GameObject lockedBG;

		[SerializeField]
		private GameObject lockedFrame;

		[SerializeField]
		private TextMeshProUGUI lockedUnlockLevelText;

		public FlowButton button;

		[SerializeField]
		private TextMeshProUGUI countText;

		[SerializeField]
		private GameObject countSign;

		[SerializeField]
		private GameObject selectedSign;

		[SerializeField]
		private GameObject plusSign;

		[SerializeField]
		private GameObject freeSign;

		[SerializeField]
		private Image[] boosterIconImages;

		[SerializeField]
		private Image[] boosterIconLockedImages;

		[SerializeField]
		private Sprite[] boosterIconSprites;

		[SerializeField]
		private Sprite[] boosterIconLockedSprites;

		private State? _currentState;

		private bool _isFree;

		public void Prepare()
		{
		}

		private void OnClick()
		{
		}

		public bool GetSelected()
		{
			return false;
		}

		private void UpdateState(State state)
		{
		}

		private void OnCountUpdated(int amount)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
