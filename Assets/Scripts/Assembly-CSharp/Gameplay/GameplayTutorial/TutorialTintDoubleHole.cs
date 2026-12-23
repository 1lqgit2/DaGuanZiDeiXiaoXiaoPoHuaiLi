using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Gameplay.GameplayTutorial
{
	public class TutorialTintDoubleHole : MonoBehaviour
	{
		[SerializeField]
		private Image tintImage;

		[SerializeField]
		private FlowButton tintButton;

		private Material _tintMaterial;

		private int _holeA_PositionXProp;

		private int _holeA_PositionYProp;

		private int _holeA_InnerWidthProp;

		private int _holeA_OuterWidthProp;

		private int _holeB_PositionXProp;

		private int _holeB_PositionYProp;

		private int _holeB_InnerWidthProp;

		private int _holeB_OuterWidthProp;

		private int _panelColorProp;

		private void Awake()
		{
		}

		public void SetOnClick(UnityAction action)
		{
		}

		public void SetOnClickDown(UnityAction action)
		{
		}

		public void SetOnClickUp(UnityAction action)
		{
		}

		public void ClearOnClick()
		{
		}

		public void ClearOnClickDown()
		{
		}

		public void ClearOnClickUp()
		{
		}

		public void BecomeTransparentInstant()
		{
		}

		public void SetColor(Color color)
		{
		}

		public void DisableHoleA()
		{
		}

		public void DisableHoleB()
		{
		}

		public void SetHoleA(float posX, float posY, float innerWidth, float outerWidth, float animDuration)
		{
		}

		public void SetHoleB(float posX, float posY, float innerWidth, float outerWidth, float animDuration)
		{
		}

		private void SetHoleWidths(int innerProp, int outerProp, float innerWidth, float outerWidth, float animDuration)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
