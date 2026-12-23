using Popups;
using Service;
using UnityEngine;

namespace Life
{
	public class LifeButtonController : MonoBehaviour
	{
		[SerializeField]
		private FlowButton button;

		[SerializeField]
		private GameObject plusGO;

		[SerializeField]
		private GameObject normalLifeIcon;

		[SerializeField]
		private GameObject unlimitedLifeIcon;

		[SerializeField]
		private GameObject normalLifeCounter;

		[SerializeField]
		private GameObject unlimitedLifeCounter;

		private float _refreshAccum;

		private void OnEnable()
		{
			if (button == null)
			{
				button = GetComponent<FlowButton>();
			}
			if (button == null)
			{
				button = GetComponentInChildren<FlowButton>(true);
			}
			if (button != null)
			{
				button.Interactable = true;
				button.OnClick.RemoveListener(OnClick);
				button.OnClick.AddListener(OnClick);
			}

			LifeHelper.Init();
			RefreshVisual();
		}

		private void OnDisable()
		{
			if (button != null)
			{
				button.OnClick.RemoveListener(OnClick);
			}
		}

		private void Update()
		{
			_refreshAccum += Time.unscaledDeltaTime;
			if (_refreshAccum < 0.5f)
			{
				return;
			}

			_refreshAccum = 0f;
			RefreshVisual();
		}

		private void RefreshVisual()
		{
			var helper = LifeHelper.Instance;
			helper?.Check();
			int count = helper != null ? helper.GetCurrentLifeCount() : PlayerPrefs.GetInt("Lives", LifeHelper.MaxLifeCount);
			UpdateButton(count);
		}

		private void UpdateButton(int count)
		{
			bool unlimited = LifeHelper.HasUnlimitedLife();

			if (plusGO != null)
			{
				plusGO.SetActive(!unlimited && count < LifeHelper.MaxLifeCount);
			}
			if (normalLifeIcon != null)
			{
				normalLifeIcon.SetActive(!unlimited);
			}
			if (unlimitedLifeIcon != null)
			{
				unlimitedLifeIcon.SetActive(unlimited);
			}
			if (normalLifeCounter != null)
			{
				normalLifeCounter.SetActive(!unlimited);
			}
			if (unlimitedLifeCounter != null)
			{
				unlimitedLifeCounter.SetActive(unlimited);
			}
		}

		private void OnClick()
		{
			if (LifeHelper.HasUnlimitedLife())
			{
				return;
			}

			Debug.Log("[LifeButton] Plus clicked -> MoreLives");
			var popups = ServiceLocator.Get<PopupController>() ?? Object.FindObjectOfType<PopupController>(true);
			if (popups != null)
			{
				popups.Open(PopupType.MoreLives);
				return;
			}
			Debug.LogWarning("[LifeButton] PopupController missing");
		}
	}
}
