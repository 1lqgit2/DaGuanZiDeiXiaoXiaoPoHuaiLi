using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Gameplay.GameplayTutorial
{
	public class TutorialTint : MonoBehaviour
	{
		[SerializeField]
		private Image tintImage;

		[SerializeField]
		private FlowButton tintButton;

		private Material _tintMaterial;

		private void Awake()
		{
			if (tintImage == null)
			{
				tintImage = GetComponent<Image>();
			}

			if (tintButton == null)
			{
				tintButton = GetComponent<FlowButton>();
			}
		}

		public void SetOnClick(UnityAction action)
		{
			EnsureButton();
			if (tintButton == null || action == null)
			{
				return;
			}

			tintButton.Interactable = true;
			tintButton.OnClick.RemoveListener(action);
			tintButton.OnClick.AddListener(action);
		}

		public void SetOnClickDown(UnityAction action)
		{
			EnsureButton();
			if (tintButton == null || action == null)
			{
				return;
			}

			tintButton.OnClickDown.RemoveListener(action);
			tintButton.OnClickDown.AddListener(action);
		}

		public void SetOnClickUp(UnityAction action)
		{
			EnsureButton();
			if (tintButton == null || action == null)
			{
				return;
			}

			tintButton.OnClickUp.RemoveListener(action);
			tintButton.OnClickUp.AddListener(action);
		}

		public void ClearOnClick()
		{
			if (tintButton == null)
			{
				return;
			}

			// UnityEvent 无 RemoveAllListeners
			tintButton.OnClick.RemoveAllListeners();
			tintButton.OnClickDown.RemoveAllListeners();
			tintButton.OnClickUp.RemoveAllListeners();
		}

		public void ClearOnClickDown()
		{
			tintButton?.OnClickDown.RemoveAllListeners();
		}

		public void ClearOnClickUp()
		{
			tintButton?.OnClickUp.RemoveAllListeners();
		}

		public void BecomeTransparentInstant()
		{
			SetColor(new Color(0f, 0f, 0f, 0f));
		}

		public void SetColor(Color color)
		{
			if (tintImage == null)
			{
				tintImage = GetComponent<Image>();
			}

			if (tintImage != null)
			{
				tintImage.material = null;
				tintImage.color = color;
				tintImage.enabled = color.a > 0.01f;
			}
		}

		public void Set(float posX, float posY, float innerWidth, float outerWidth, float animDuration)
		{
			// 还原版：不做挖孔动画，仅保证遮罩可见
			gameObject.SetActive(true);
			SetColor(new Color(0f, 0f, 0f, 0.45f));
		}

		private void EnsureButton()
		{
			if (tintButton != null)
			{
				return;
			}

			tintButton = GetComponent<FlowButton>();
			if (tintButton == null)
			{
				tintButton = gameObject.AddComponent<FlowButton>();
			}
		}

		private void OnDestroy()
		{
			ClearOnClick();
		}
	}
}
