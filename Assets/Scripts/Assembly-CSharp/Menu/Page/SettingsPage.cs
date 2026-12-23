using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Menu.Page
{
	public class SettingsPage : BasePage
	{
		[SerializeField]
		private OnOffButton musicButton;

		[SerializeField]
		private OnOffButton sfxButton;

		[SerializeField]
		private OnOffButton hapticButton;

		[SerializeField]
		private FlowButton supportButton;

		[SerializeField]
		private FlowButton termsButton;

		[SerializeField]
		private FlowButton privacyButton;

		[SerializeField]
		private Button debugButton;

		[SerializeField]
		private TextMeshProUGUI debugText;

		private int _debugTapCount;

		private float _debugFirstTapTime;

		private const float DebugTapWindow = 0.6f;

		private const string PrivacyUrl = "https://www.flowgames.net/privacy";

		private const string TermsUrl = "https://www.flowgames.net/termsofservice";

		private const string ContactMail = "contact@flowgames.net";

		public override void Prepare()
		{
			ResolveButtonsIfNeeded();
			BindToggle(musicButton, OnMusicButtonClicked);
			BindToggle(sfxButton, OnSfxButtonClicked);
			BindToggle(hapticButton, OnHapticButtonClicked);
			Bind(supportButton, OnSupportClicked);
			Bind(termsButton, OnTermsClicked);
			Bind(privacyButton, OnPrivacyClicked);
			RefreshToggleStates();
		}

		private void OnEnable()
		{
			Prepare();
		}

		private void ResolveButtonsIfNeeded()
		{
			if (musicButton != null && sfxButton != null && hapticButton != null)
			{
				return;
			}

			var toggles = GetComponentsInChildren<OnOffButton>(true);
			foreach (var t in toggles)
			{
				if (t == null) continue;
				string n = t.gameObject.name.ToLowerInvariant();
				if (musicButton == null && n.Contains("music")) musicButton = t;
				else if (sfxButton == null && (n.Contains("sound") || n.Contains("sfx") || n.Contains("audio"))) sfxButton = t;
				else if (hapticButton == null && (n.Contains("haptic") || n.Contains("vibrat"))) hapticButton = t;
			}
		}

		private static void Bind(FlowButton button, UnityEngine.Events.UnityAction action)
		{
			if (button == null)
			{
				return;
			}

			button.Interactable = true;
			button.OnClick.RemoveListener(action);
			button.OnClick.AddListener(action);
		}

		private static void BindToggle(OnOffButton button, UnityEngine.Events.UnityAction action)
		{
			Bind(button, action);
		}

		private void RefreshToggleStates()
		{
			musicButton?.SetState(PlayerPrefs.GetInt("Music", 1) == 1);
			sfxButton?.SetState(PlayerPrefs.GetInt("Sfx", 1) == 1);
			hapticButton?.SetState(PlayerPrefs.GetInt("Haptic", 1) == 1);
			AudioListener.volume = PlayerPrefs.GetInt("Music", 1) == 1 ? 1f : 0f;
		}

		private void OnMusicButtonClicked()
		{
			bool next = PlayerPrefs.GetInt("Music", 1) == 0;
			PlayerPrefs.SetInt("Music", next ? 1 : 0);
			PlayerPrefs.Save();
			musicButton?.SetState(next);
			AudioListener.volume = next ? 1f : 0f;
			Debug.Log($"[Settings] Music={(next ? "on" : "off")}");
		}

		private void OnSfxButtonClicked()
		{
			bool next = PlayerPrefs.GetInt("Sfx", 1) == 0;
			PlayerPrefs.SetInt("Sfx", next ? 1 : 0);
			PlayerPrefs.Save();
			sfxButton?.SetState(next);
			Debug.Log($"[Settings] Sound={(next ? "on" : "off")}");
		}

		private void OnHapticButtonClicked()
		{
			bool next = PlayerPrefs.GetInt("Haptic", 1) == 0;
			PlayerPrefs.SetInt("Haptic", next ? 1 : 0);
			PlayerPrefs.Save();
			hapticButton?.SetState(next);
			Debug.Log($"[Settings] Vibration={(next ? "on" : "off")}");
		}

		private void OnSupportClicked()
		{
			OpenMail(ContactMail, "疯狂砸罐子 客服", "");
		}

		private void OnPrivacyClicked()
		{
			Application.OpenURL(PrivacyUrl);
		}

		private void OnTermsClicked()
		{
			Application.OpenURL(TermsUrl);
		}

		private void OpenMail(string address, string subject = "", string body = "")
		{
			string url = $"mailto:{address}?subject={UnityEngine.Networking.UnityWebRequest.EscapeURL(subject)}&body={UnityEngine.Networking.UnityWebRequest.EscapeURL(body)}";
			Application.OpenURL(url);
		}

		private void OnDebugTap()
		{
		}

		private void OnMultiTapTriggered()
		{
		}
	}
}
