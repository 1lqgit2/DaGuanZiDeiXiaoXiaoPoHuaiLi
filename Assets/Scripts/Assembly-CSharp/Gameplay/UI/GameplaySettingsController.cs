using System.Collections;
using Level;
using Scene;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI
{
	public class GameplaySettingsController : MonoBehaviour
	{
		[SerializeField]
		private FlowButton settingsButton;

		[SerializeField]
		private GameObject tint;

		[SerializeField]
		private OnOffButton musicButton;

		[SerializeField]
		private OnOffButton sfxButton;

		[SerializeField]
		private OnOffButton hapticButton;

		[SerializeField]
		private FlowButton exitButton;

		[SerializeField]
		private FlowButton tintButton;

		[SerializeField]
		private Image settingsButtonBGImage;

		[SerializeField]
		private Sprite[] settingsButtonBGSprites;

		private bool _open;

		public void Init(LevelData levelData)
		{
			SetCallbacks();
			SetStates();
			SetVisible(false);

			if (settingsButtonBGImage != null && settingsButtonBGSprites != null && settingsButtonBGSprites.Length > 0)
			{
				int idx = levelData != null ? Mathf.Clamp((int)levelData.difficulty, 0, settingsButtonBGSprites.Length - 1) : 0;
				if (settingsButtonBGSprites[idx] != null)
				{
					settingsButtonBGImage.sprite = settingsButtonBGSprites[idx];
				}
			}
		}

		private void OnSettingsClick()
		{
			SetVisible(!_open);
		}

		private void SetVisible(bool on)
		{
			_open = on;
			if (tint != null)
			{
				tint.SetActive(on);
			}
			if (musicButton != null) musicButton.gameObject.SetActive(on);
			if (sfxButton != null) sfxButton.gameObject.SetActive(on);
			if (hapticButton != null) hapticButton.gameObject.SetActive(on);
			if (exitButton != null) exitButton.gameObject.SetActive(on);
		}

		private void SetStates()
		{
			bool music = PlayerPrefs.GetInt("Music", 1) == 1;
			bool sfx = PlayerPrefs.GetInt("Sfx", 1) == 1;
			bool haptic = PlayerPrefs.GetInt("Haptic", 1) == 1;
			musicButton?.SetState(music);
			sfxButton?.SetState(sfx);
			hapticButton?.SetState(haptic);
		}

		private void SetCallbacks()
		{
			Bind(settingsButton, OnSettingsClick);
			Bind(exitButton, OnExitClicked);
			Bind(tintButton, OnTintClicked);
			Bind(musicButton, OnMusicButtonClicked);
			Bind(sfxButton, OnSfxButtonClicked);
			Bind(hapticButton, OnHapticButtonClicked);
		}

		private static void Bind(FlowButton button, UnityEngine.Events.UnityAction action)
		{
			if (button == null) return;
			button.Interactable = true;
			button.OnClick.RemoveListener(action);
			button.OnClick.AddListener(action);
		}

		private void OnTintClicked()
		{
			if (_open)
			{
				StartCoroutine(CloseAfterOneFrame());
			}
		}

		private IEnumerator CloseAfterOneFrame()
		{
			yield return null;
			SetVisible(false);
		}

		private void OnExitClicked()
		{
			SetVisible(false);
			var popups = Service.ServiceLocator.Get<Popups.PopupController>()
			             ?? Object.FindObjectOfType<Popups.PopupController>(true);
			if (popups != null)
			{
				popups.Open(Popups.PopupType.LevelExit);
			}
			else
			{
				SceneHandler.LoadScene(SceneType.Menu);
			}
		}

		private void OnMusicButtonClicked()
		{
			bool next = PlayerPrefs.GetInt("Music", 1) == 0;
			PlayerPrefs.SetInt("Music", next ? 1 : 0);
			PlayerPrefs.Save();
			musicButton?.SetState(next);
			AudioListener.volume = next ? 1f : 0f;
		}

		private void OnSfxButtonClicked()
		{
			bool next = PlayerPrefs.GetInt("Sfx", 1) == 0;
			PlayerPrefs.SetInt("Sfx", next ? 1 : 0);
			PlayerPrefs.Save();
			sfxButton?.SetState(next);
		}

		private void OnHapticButtonClicked()
		{
			bool next = PlayerPrefs.GetInt("Haptic", 1) == 0;
			PlayerPrefs.SetInt("Haptic", next ? 1 : 0);
			PlayerPrefs.Save();
			hapticButton?.SetState(next);
		}
	}
}
