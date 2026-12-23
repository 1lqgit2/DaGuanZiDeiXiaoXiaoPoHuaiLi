using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Gameplay.GameplayTutorial
{
	public class TutorialTintRect : MonoBehaviour
	{
		[SerializeField]
		private Image tintImage;

		[SerializeField]
		private FlowButton tintButton;

		private Material _tintMaterial;

		private int _holePositionXProp;

		private int _holePositionYProp;

		private int _holeInnerWidthProp;

		private int _holeInnerHeightProp;

		private int _holeOuterWidthProp;

		private int _holeOuterHeightProp;

		private int _holeRadiusProp;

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

		public void SetRadius(float radius)
		{
		}

		public void Set(float posX, float posY, float innerWidth, float innerHeight, float outerWidth, float outerHeight, float radius, float animDuration)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
