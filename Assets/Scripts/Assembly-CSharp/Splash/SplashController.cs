using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Scene;

namespace Splash
{
	/// <summary>
	/// 还原用启动流程：展示 Splash → 进入 Menu。
	/// （原 IL2CPP 方法体无法恢复，此为实现可游玩的最小替代逻辑）
	/// </summary>
	public class SplashController : MonoBehaviour
	{
		[SerializeField]
		private Image flowSplash;

		[SerializeField]
		private Image gameSplash;

		[SerializeField]
		private GameObject wrongEnvironmentPopup;

		[SerializeField]
		private GameObject consentPopup;

		[SerializeField]
		private FlowButton consentButton;

		[SerializeField]
		private ShaderVariantCollection shaderCollection;

		private bool _adInitFinished;

		private IEnumerator Start()
		{
			if (wrongEnvironmentPopup != null)
			{
				wrongEnvironmentPopup.SetActive(false);
			}
			if (consentPopup != null)
			{
				consentPopup.SetActive(false);
			}

			if (flowSplash != null)
			{
				flowSplash.gameObject.SetActive(true);
				SetImageAlpha(flowSplash, 1f);
			}
			if (gameSplash != null)
			{
				gameSplash.gameObject.SetActive(false);
			}

			if (shaderCollection != null)
			{
				shaderCollection.WarmUp();
			}

			yield return PlayIntroVisualsRoutine();
			yield return RunOperationsRoutine();
			LoadNextScene();
		}

		private IEnumerator PlayIntroVisualsRoutine()
		{
			// Flow logo
			if (flowSplash != null)
			{
				flowSplash.gameObject.SetActive(true);
				yield return FadeImage(flowSplash, 0f, 1f, 0.35f);
				yield return new WaitForSeconds(0.8f);
				yield return FadeImage(flowSplash, 1f, 0f, 0.35f);
				flowSplash.gameObject.SetActive(false);
			}

			// Game splash
			if (gameSplash != null)
			{
				gameSplash.gameObject.SetActive(true);
				yield return FadeImage(gameSplash, 0f, 1f, 0.35f);
				yield return new WaitForSeconds(1.0f);
			}
		}

		private IEnumerator RunOperationsRoutine()
		{
			// 原逻辑含广告/远程配置等初始化；还原版跳过，仅保留短暂等待。
			_adInitFinished = true;
			yield return null;
			yield return new WaitForSeconds(0.2f);
		}

		private void LoadNextScene()
		{
			// 第一次进游戏：直接进第 1 关新手教程
			if (!Gameplay.GameplayTutorial.TutorialProgress.IsIntroDone())
			{
				PlayerPrefs.SetInt("CurrentLevel", 1);
				PlayerPrefs.Save();
				Debug.Log("[Splash] First launch -> Gameplay tutorial");
				SceneHandler.LoadScene(SceneType.Gameplay);
				return;
			}

			SceneHandler.LoadScene(SceneType.Menu);
		}

		private bool TryShowWrongEnvironmentPopup()
		{
			return false;
		}

		private static IEnumerator FadeImage(Image image, float from, float to, float duration)
		{
			if (image == null)
			{
				yield break;
			}

			float t = 0f;
			SetImageAlpha(image, from);
			while (t < duration)
			{
				t += Time.deltaTime;
				float a = Mathf.Lerp(from, to, duration <= 0f ? 1f : t / duration);
				SetImageAlpha(image, a);
				yield return null;
			}
			SetImageAlpha(image, to);
		}

		private static void SetImageAlpha(Image image, float alpha)
		{
			if (image == null)
			{
				return;
			}
			Color c = image.color;
			c.a = alpha;
			image.color = c;
		}
	}
}
