using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace Scene
{
	/// <summary>
	/// 还原用场景切换。切场景时使用 Resources/LoadingCanvas（蓝底 + 大炮图标 + Loading...）。
	/// </summary>
	public static class SceneHandler
	{
		private static SceneType _currentScene = SceneType.None;
		private static GameObject _loadingCanvas;
		private static bool _isLoading;

		public static bool IsInLoading => _isLoading;

		public static event Action<SceneType, SceneType> OnSceneChange;
		public static event Action OnLoadingDisappear;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		public static void Init()
		{
			_currentScene = SceneType.None;
			_isLoading = false;
		}

		public static void LoadScene(SceneType nextScene, bool forceDisableLoading = false)
		{
			if (_isLoading)
			{
				Debug.LogWarning($"[SceneHandler] Already loading, ignore request: {nextScene}");
				return;
			}

			SceneType current = GetCurrentScene();
			if (current == nextScene && current != SceneType.None)
			{
				return;
			}

			var runner = GetRunner();
			runner.StartCoroutine(LoadingRoutine(current, nextScene, forceDisableLoading));
		}

		public static IEnumerator LoadingRoutine(SceneType currentScene, SceneType nextScene, bool forceDisableLoading = false)
		{
			// 注意：不要在带 finally 的 try 里 yield，部分情况下结束回调会丢
			_isLoading = true;
			bool showLoading = !forceDisableLoading && ShouldShowLoading(currentScene, nextScene);
			bool loadingShown = false;

			if (showLoading)
			{
				try
				{
					EnsureLoadingCanvas(true);
					loadingShown = _loadingCanvas != null && _loadingCanvas.activeInHierarchy;
				}
				catch (Exception e)
				{
					Debug.LogWarning($"[SceneHandler] EnsureLoadingCanvas(show) failed: {e.Message}");
					loadingShown = false;
				}

				if (loadingShown)
				{
					yield return null;
				}
			}

			OnSceneChange?.Invoke(currentScene, nextScene);

			string sceneName = ToUnitySceneName(nextScene);
			AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
			if (op == null)
			{
				Debug.LogError($"[SceneHandler] Failed to load scene: {sceneName}");
				FinishLoading(showLoading || loadingShown);
				yield break;
			}

			while (!op.isDone)
			{
				yield return null;
			}

			_currentScene = nextScene;
			FinishLoading(showLoading || loadingShown);
		}

		private static void FinishLoading(bool notifyDisappear)
		{
			if (notifyDisappear)
			{
				try
				{
					EnsureLoadingCanvas(false);
				}
				catch (Exception e)
				{
					Debug.LogWarning($"[SceneHandler] EnsureLoadingCanvas(hide) failed: {e.Message}");
				}
			}

			_isLoading = false;

			if (notifyDisappear)
			{
				try
				{
					OnLoadingDisappear?.Invoke();
				}
				catch (Exception e)
				{
					Debug.LogWarning($"[SceneHandler] OnLoadingDisappear failed: {e.Message}");
				}
			}
		}

		private static bool ShouldShowLoading(SceneType currentScene, SceneType nextScene)
		{
			// Splash→Menu 可不遮；其余切换显示原作 Loading
			if (currentScene == SceneType.None || currentScene == SceneType.Splash)
			{
				return nextScene == SceneType.Gameplay;
			}
			return true;
		}

		public static SceneType GetCurrentScene()
		{
			if (_currentScene != SceneType.None)
			{
				return _currentScene;
			}

			string active = SceneManager.GetActiveScene().name;
			switch (active)
			{
				case "Splash":
					return SceneType.Splash;
				case "Menu":
					return SceneType.Menu;
				case "Gameplay":
					return SceneType.Gameplay;
				default:
					return SceneType.None;
			}
		}

		private static string ToUnitySceneName(SceneType type)
		{
			switch (type)
			{
				case SceneType.Splash:
					return "Splash";
				case SceneType.Menu:
					return "Menu";
				case SceneType.Gameplay:
					return "Gameplay";
				default:
					return "Menu";
			}
		}

		private static MonoBehaviour GetRunner()
		{
			var go = GameObject.Find("SceneHandlerRunner");
			if (go == null)
			{
				go = new GameObject("SceneHandlerRunner");
				UnityEngine.Object.DontDestroyOnLoad(go);
				go.AddComponent<SceneHandlerRunner>();
			}
			return go.GetComponent<SceneHandlerRunner>();
		}

		private static void EnsureLoadingCanvas(bool visible)
		{
			if (!visible)
			{
				if (_loadingCanvas != null)
				{
					_loadingCanvas.SetActive(false);
				}
				return;
			}

			if (_loadingCanvas == null)
			{
				_loadingCanvas = CreateLoadingCanvasFromPrefab();
				if (_loadingCanvas == null)
				{
					_loadingCanvas = CreateFallbackLoadingCanvas();
				}
			}

			if (_loadingCanvas != null)
			{
				FixLoadingCanvas(_loadingCanvas);
				_loadingCanvas.SetActive(true);
				_loadingCanvas.transform.SetAsLastSibling();
			}
		}

		private static GameObject CreateLoadingCanvasFromPrefab()
		{
			var prefab = Resources.Load<GameObject>("LoadingCanvas");
			if (prefab == null)
			{
				Debug.LogWarning("[SceneHandler] Resources/LoadingCanvas missing");
				return null;
			}

			var go = UnityEngine.Object.Instantiate(prefab);
			go.name = "LoadingCanvas";
			UnityEngine.Object.DontDestroyOnLoad(go);
			return go;
		}

		private static void FixLoadingCanvas(GameObject root)
		{
			if (root == null)
			{
				return;
			}

			if (root.transform.localScale == Vector3.zero)
			{
				root.transform.localScale = Vector3.one;
			}

			var canvas = root.GetComponent<Canvas>();
			if (canvas != null)
			{
				canvas.renderMode = RenderMode.ScreenSpaceOverlay;
				canvas.sortingOrder = 9999;
				canvas.enabled = true;
			}

			var scaler = root.GetComponent<CanvasScaler>();
			if (scaler != null)
			{
				scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
				scaler.referenceResolution = new Vector2(1125f, 2436f);
				scaler.matchWidthOrHeight = 1f;
			}

			// BG 铺满
			var bg = FindDeep(root.transform, "BG");
			if (bg != null)
			{
				var rt = bg as RectTransform;
				if (rt != null)
				{
					rt.anchorMin = Vector2.zero;
					rt.anchorMax = Vector2.one;
					rt.offsetMin = Vector2.zero;
					rt.offsetMax = Vector2.zero;
				}

				var img = bg.GetComponent<Image>();
				if (img != null)
				{
					// 参考图：纯蓝底
					img.color = new Color(0f, 0.196f, 0.627f, 1f);
					img.sprite = null;
					img.enabled = true;
				}
			}

			var gradient = FindDeep(root.transform, "BGGradient");
			if (gradient != null)
			{
				var img = gradient.GetComponent<Image>();
				if (img != null)
				{
					var sp = LoadLoadingSprite("Loading/LoadingBG");
					if (sp != null)
					{
						img.sprite = sp;
						img.material = null;
						img.preserveAspect = true;
						img.color = Color.white;
					}
				}
			}

			var icon = FindDeep(root.transform, "Icon");
			if (icon != null)
			{
				var img = icon.GetComponent<Image>();
				if (img != null)
				{
					var sp = LoadLoadingSprite("Loading/LoadingIcon");
					if (sp != null)
					{
						img.sprite = sp;
						img.material = null;
						img.preserveAspect = true;
						img.color = Color.white;
						img.type = Image.Type.Simple;
						img.useSpriteMesh = false;
					}
					img.enabled = true;
				}

				var rt = icon as RectTransform;
				if (rt != null)
				{
					rt.anchorMin = new Vector2(0.5f, 0.5f);
					rt.anchorMax = new Vector2(0.5f, 0.5f);
					rt.pivot = new Vector2(0.5f, 0.5f);
					rt.anchoredPosition = new Vector2(0f, 80f);
					rt.sizeDelta = new Vector2(680f, 420f);
				}
			}

			var loadingText = FindDeep(root.transform, "LoadingText");
			if (loadingText != null)
			{
				loadingText.gameObject.SetActive(true);
				var tmp = loadingText.GetComponent<TextMeshProUGUI>();
				if (tmp != null)
				{
					tmp.text = "加载中...";
					tmp.enabled = true;
				}

				var rt = loadingText as RectTransform;
				if (rt != null)
				{
					rt.anchorMin = new Vector2(0.5f, 0f);
					rt.anchorMax = new Vector2(0.5f, 0f);
					rt.pivot = new Vector2(0.5f, 0.5f);
					rt.anchoredPosition = new Vector2(0f, 280f);
					rt.sizeDelta = new Vector2(600f, 100f);
				}
			}
		}

		private static Sprite LoadLoadingSprite(string resourcePath)
		{
			var sp = Resources.Load<Sprite>(resourcePath);
			if (sp != null)
			{
				return sp;
			}

			var sprites = Resources.LoadAll<Sprite>(resourcePath);
			if (sprites != null && sprites.Length > 0)
			{
				return sprites[0];
			}

			var tex = Resources.Load<Texture2D>(resourcePath);
			if (tex == null)
			{
				return null;
			}

			return Sprite.Create(
				tex,
				new Rect(0f, 0f, tex.width, tex.height),
				new Vector2(0.5f, 0.5f),
				100f,
				0,
				SpriteMeshType.FullRect);
		}

		private static Transform FindDeep(Transform root, string name)
		{
			if (root == null)
			{
				return null;
			}

			if (root.name == name)
			{
				return root;
			}

			for (int i = 0; i < root.childCount; i++)
			{
				var found = FindDeep(root.GetChild(i), name);
				if (found != null)
				{
					return found;
				}
			}

			return null;
		}

		private static GameObject CreateFallbackLoadingCanvas()
		{
			var go = new GameObject("LoadingCanvas");
			UnityEngine.Object.DontDestroyOnLoad(go);
			var canvas = go.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 9999;
			var scaler = go.AddComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1125f, 2436f);
			scaler.matchWidthOrHeight = 1f;
			go.AddComponent<GraphicRaycaster>();

			var panel = new GameObject("BG", typeof(RectTransform), typeof(Image));
			panel.transform.SetParent(go.transform, false);
			var rt = panel.GetComponent<RectTransform>();
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.offsetMin = Vector2.zero;
			rt.offsetMax = Vector2.zero;
			panel.GetComponent<Image>().color = new Color(0f, 0.196f, 0.627f, 1f);

			var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
			iconGo.transform.SetParent(go.transform, false);
			var irt = iconGo.GetComponent<RectTransform>();
			irt.anchorMin = irt.anchorMax = irt.pivot = new Vector2(0.5f, 0.5f);
			irt.anchoredPosition = new Vector2(0f, 80f);
			irt.sizeDelta = new Vector2(680f, 420f);
			var iimg = iconGo.GetComponent<Image>();
			iimg.sprite = LoadLoadingSprite("Loading/LoadingIcon");
			iimg.preserveAspect = true;

			var textGo = new GameObject("LoadingText", typeof(RectTransform));
			textGo.transform.SetParent(go.transform, false);
			var trt = textGo.GetComponent<RectTransform>();
			trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0f);
			trt.pivot = new Vector2(0.5f, 0.5f);
			trt.anchoredPosition = new Vector2(0f, 280f);
			trt.sizeDelta = new Vector2(600f, 100f);
			var tmp = textGo.AddComponent<TextMeshProUGUI>();
			tmp.text = "加载中...";
			tmp.alignment = TextAlignmentOptions.Center;
			tmp.fontSize = 64f;
			tmp.color = Color.white;

			return go;
		}

		private sealed class SceneHandlerRunner : MonoBehaviour
		{
		}
	}
}
