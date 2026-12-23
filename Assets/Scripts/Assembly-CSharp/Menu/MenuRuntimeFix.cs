using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
namespace Menu
{
	/// <summary>
	/// 还原工程运行时修复：只修明确坏掉的图标，禁止误替换商店背景/按钮。
	/// </summary>
	public static class MenuRuntimeFix
	{
		private static readonly Dictionary<string, Sprite> ResourceSprites = new Dictionary<string, Sprite>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Apply()
		{
			EnsureEventSystem();
			FixCanvases();
			DisableBlockingCanvases();
			FixBrokenUiMaterials();
			SanitizeShopDecor();
			RestoreShopPurchaseButtons();
			FixNavAndHudIcons();
			FixShopPrices();
			HideNoAdsAndSdkUi();
			DisableTutorialOverlays();
			EnsureBootstrap();
		}

		/// <summary>
		/// 去掉去广告入口与相关 SDK 残留 UI（商店金币区保持不变）。
		/// </summary>
		public static void HideNoAdsAndSdkUi()
		{
			string[] hideNames =
			{
				"NoAdsMenuIcon", "NoAdsPopup", "NoAds", "NoAdsIcon", "NoAdsIconFull",
				"ConsentPopup", "ATTPopup"
			};

			var transforms = Object.FindObjectsOfType<Transform>(true);
			foreach (var t in transforms)
			{
				if (t == null)
				{
					continue;
				}

				foreach (var n in hideNames)
				{
					if (t.name == n)
					{
						t.gameObject.SetActive(false);
						break;
					}
				}

				// 商店里若有 NoAds 商品条目
				if (t.name.IndexOf("NoAds", System.StringComparison.OrdinalIgnoreCase) >= 0
				    && IsUnderShop(t))
				{
					t.gameObject.SetActive(false);
				}
			}
		}

		private static bool IsUnderShop(Transform t)
		{
			while (t != null)
			{
				string n = t.name;
				if (n.IndexOf("Shop", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				t = t.parent;
			}
			return false;
		}

		private static void EnsureBootstrap()
		{
			if (Object.FindObjectOfType<MenuIconFixBootstrap>() != null)
			{
				return;
			}
			var go = new GameObject("MenuIconFixBootstrap");
			Object.DontDestroyOnLoad(go);
			go.AddComponent<MenuIconFixBootstrap>();
		}

		private static void EnsureEventSystem()
		{
			if (Object.FindObjectOfType<EventSystem>() != null)
			{
				return;
			}

			var go = new GameObject("EventSystem");
			go.AddComponent<EventSystem>();
			go.AddComponent<StandaloneInputModule>();
		}

		private static void FixCanvases()
		{
			var mainCam = Camera.main;
			var canvases = Object.FindObjectsOfType<Canvas>(true);
			foreach (var canvas in canvases)
			{
				if (canvas == null)
				{
					continue;
				}

				if (canvas.transform.localScale == Vector3.zero)
				{
					canvas.transform.localScale = Vector3.one;
				}

				if (canvas.renderMode == RenderMode.WorldSpace && canvas.worldCamera == null && mainCam != null)
				{
					canvas.worldCamera = mainCam;
				}

				string n = canvas.gameObject.name;
				bool isBigDecor = n == "HomeBig" || n == "ShopBig" || n == "SettingsBig";
				if (isBigDecor)
				{
					var raycaster = canvas.GetComponent<GraphicRaycaster>();
					if (raycaster != null)
					{
						raycaster.enabled = false;
					}
					DisableRaycastTargets(canvas.transform);
					continue;
				}

				if (canvas.GetComponent<GraphicRaycaster>() == null)
				{
					canvas.gameObject.AddComponent<GraphicRaycaster>();
				}
			}
		}

		private static void DisableRaycastTargets(Transform root)
		{
			var graphics = root.GetComponentsInChildren<Graphic>(true);
			foreach (var g in graphics)
			{
				if (g != null)
				{
					g.raycastTarget = false;
				}
			}
		}

		private static void FixBrokenUiMaterials()
		{
			var images = Object.FindObjectsOfType<Image>(true);
			foreach (var img in images)
			{
				if (img == null)
				{
					continue;
				}

				// 只清明显坏掉的特效材质，避免动到按钮/九宫格
				string goName = img.gameObject.name;
				bool clearShine = goName.Contains("Shine") || goName == "RewardIcon";
				if (img.material != null && clearShine)
				{
					string matName = img.material.name;
					if (matName.Contains("Shine") || matName.Contains("CircularCutout") || matName.Contains("Arnold"))
					{
						img.material = null;
					}
				}

				if (img.color.a < 0.01f && (goName == "RewardIcon" || goName == "CoinIcon" || goName == "LifeIcon"))
				{
					var c = img.color;
					c.a = 1f;
					img.color = c;
				}
			}
		}

		/// <summary>
		/// 不再关闭 ShopBig 图标（选中商店时需要显示）。
		/// 仅确保导航图标用正确的摊位贴图，避免再被错换成金币堆。
		/// </summary>
		public static void SanitizeShopDecor()
		{
			FixNavShopIcons();
		}

		/// <summary>
		/// 底部导航商店图标（Small/Big）统一用摊位贴图。
		/// </summary>
		public static void FixNavShopIcons()
		{
			var images = Object.FindObjectsOfType<Image>(true);
			foreach (var img in images)
			{
				if (img == null)
				{
					continue;
				}

				string goName = img.gameObject.name;
				if (goName != "Icon")
				{
					continue;
				}

				bool underShopSmall = IsUnderNamed(img.transform, "ShopSmall");
				bool underShopBig = IsUnderNamed(img.transform, "ShopBig");
				if (!underShopSmall && !underShopBig)
				{
					continue;
				}

				img.gameObject.SetActive(true);
				ApplySprite(img, "UIIcons/ShopIcon", setNativeSize: false);
				img.type = Image.Type.Simple;
				img.preserveAspect = true;
			}

			// ShopBig 的 Text（Shop 字）保持可见
			var transforms = Object.FindObjectsOfType<Transform>(true);
			foreach (var t in transforms)
			{
				if (t == null || t.name != "Text")
				{
					continue;
				}

				if (IsUnderNamed(t, "ShopBig") && IsUnderNamed(t, "Content"))
				{
					t.gameObject.SetActive(true);
				}
			}
		}

		/// <summary>
		/// 若购买按钮曾被错换成金币贴图，恢复绿色按钮。
		/// </summary>
		public static void RestoreShopPurchaseButtons()
		{
			var images = Object.FindObjectsOfType<Image>(true);
			foreach (var img in images)
			{
				if (img == null)
				{
					continue;
				}

				string goName = img.gameObject.name;
				bool isPurchaseVisual =
					goName == "GreenButton" ||
					goName == "PurchaseButton" ||
					IsUnderNamed(img.transform, "GreenButton") ||
					IsUnderNamed(img.transform, "PurchaseButton");

				if (!isPurchaseVisual)
				{
					continue;
				}

				// 跳过价格文字节点上的 Image（一般没有）
				if (goName == "PriceText" || goName == "RewardIcon" || goName == "RewardText")
				{
					continue;
				}

				string spriteName = img.sprite != null ? img.sprite.name : string.Empty;
				bool looksWrong =
					img.sprite == null ||
					spriteName.IndexOf("coin", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
					spriteName.IndexOf("ShopCoins", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
					spriteName.IndexOf("Runtime", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
					spriteName.IndexOf("ShopIcon", System.StringComparison.OrdinalIgnoreCase) >= 0;

				if (!looksWrong && spriteName.IndexOf("Green", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					continue;
				}

				if (!looksWrong && spriteName.IndexOf("ShopButton", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					continue;
				}

				// 绿色按钮本体才替换；PurchaseButton 根上可能是透明点击区
				if (goName == "GreenButton" || (IsUnderNamed(img.transform, "GreenButton") && goName != "PriceText"))
				{
					ApplySprite(img, "UIIcons/GreenButton", setNativeSize: false);
					img.type = Image.Type.Sliced;
				}
				else if (looksWrong && (goName == "Button" || goName == "BG" || goName == "Back") && IsUnderNamed(img.transform, "PurchaseButton"))
				{
					ApplySprite(img, "UIIcons/GreenButton", setNativeSize: false);
					img.type = Image.Type.Sliced;
				}
			}
		}

		/// <summary>
		/// 仅修复底部导航商店图标与顶栏金币/生命，绝不扫全商店树。
		/// </summary>
		public static void FixNavAndHudIcons()
		{
			FixNavShopIcons();

			var images = Object.FindObjectsOfType<Image>(true);
			foreach (var img in images)
			{
				if (img == null)
				{
					continue;
				}

				string goName = img.gameObject.name;
				string path = null;

				if (goName == "CoinIcon")
				{
					path = "UIIcons/CoinIcon";
				}
				else if (goName == "LifeIcon")
				{
					path = "UIIcons/LifeIcon";
				}
				else if (goName == "BrokenLife" || goName == "BrokenHeart")
				{
					path = "UIIcons/BrokenLife";
				}

				if (path == null)
				{
					continue;
				}

				ApplySprite(img, path, setNativeSize: false);
			}
		}

		// 兼容旧调用名
		public static void FixCommonUiIcons()
		{
			SanitizeShopDecor();
			RestoreShopPurchaseButtons();
			FixNavAndHudIcons();
			FixShopPrices();
			HideNoAdsAndSdkUi();
		}

		public static void FixShopRewardIcons()
		{
			// 旧逻辑会把商店下所有 Image 换成金币图；改为只走安全路径
			SanitizeShopDecor();
			RestoreShopPurchaseButtons();
			FixNavAndHudIcons();

			// 金币包图标交给 CoinOnlyShopItem（会关 IconParticle/Glow）
			var items = Object.FindObjectsOfType<Shop.CoinOnlyShopItem>(true);
			foreach (var item in items)
			{
				item?.RefreshDisplay();
			}

			// 兜底：场景里残留的 IconParticle / CoinGlow 全部关掉
			var transforms = Object.FindObjectsOfType<Transform>(true);
			foreach (var tr in transforms)
			{
				if (tr == null)
				{
					continue;
				}

				string n = tr.name;
				if (n == "IconParticle" || n == "CoinGlow" || n == "CoinGlowDark" || n == "CoinHitParticle")
				{
					tr.gameObject.SetActive(false);
				}
			}
		}

		public static Sprite GetUiSprite(string resourcePath)
		{
			return GetOrCreateResourceSprite(resourcePath);
		}

		/// <summary>
		/// 按商店条目的 IAP 类型写入价格/数量；并清掉残留的 ---。
		/// </summary>
		public static void FixShopPrices()
		{
			var allItems = Object.FindObjectsOfType<Shop.ShopItemBase>(true);
			foreach (var item in allItems)
			{
				if (item != null)
				{
					item.RefreshDisplay();
				}
			}

			foreach (var tmp in Object.FindObjectsOfType<TMPro.TextMeshProUGUI>(true))
			{
				if (tmp == null)
				{
					continue;
				}

				if (tmp.text != "---" && tmp.text != "--")
				{
					continue;
				}

				var parentItem = tmp.GetComponentInParent<Shop.ShopItemBase>();
				if (parentItem != null)
				{
					parentItem.RefreshDisplay();
				}
				else if (tmp.gameObject.name.IndexOf("Price", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					tmp.text = "0,99$";
					tmp.ForceMeshUpdate(true);
				}
			}
		}

		private static void ApplySprite(Image img, string path, bool setNativeSize)
		{
			var sp = GetOrCreateResourceSprite(path);
			if (sp == null)
			{
				return;
			}
			img.sprite = sp;
			img.material = null;
			img.enabled = true;
			img.preserveAspect = true;
			var c = img.color;
			c.a = 1f;
			img.color = c;
			if (setNativeSize)
			{
				img.SetNativeSize();
			}
		}

		private static bool IsUnderNamed(Transform t, string namePart)
		{
			while (t != null)
			{
				if (t.name.IndexOf(namePart, System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				t = t.parent;
			}
			return false;
		}

		private static Sprite GetOrCreateResourceSprite(string resourcePath)
		{
			if (string.IsNullOrEmpty(resourcePath))
			{
				return null;
			}

			string path = resourcePath;
			if (!path.Contains("/"))
			{
				path = "UIIcons/" + resourcePath;
			}

			if (ResourceSprites.TryGetValue(path, out var cached) && cached != null)
			{
				return cached;
			}

			Sprite loaded = TryLoadSprite(path);
			if (loaded == null && path.StartsWith("ShopIcons/"))
			{
				loaded = TryLoadSprite("UIIcons/" + path.Substring("ShopIcons/".Length));
			}
			if (loaded == null && path.StartsWith("UIIcons/"))
			{
				loaded = TryLoadSprite("ShopIcons/" + path.Substring("UIIcons/".Length));
			}

			if (loaded != null)
			{
				ResourceSprites[path] = loaded;
			}
			else
			{
				Debug.LogWarning($"[MenuRuntimeFix] Missing Resources/{path}");
			}
			return loaded;
		}

		private static Sprite TryLoadSprite(string path)
		{
			var asSprite = Resources.Load<Sprite>(path);
			if (asSprite != null)
			{
				return asSprite;
			}

			var sprites = Resources.LoadAll<Sprite>(path);
			if (sprites != null && sprites.Length > 0)
			{
				return sprites[0];
			}

			var tex = Resources.Load<Texture2D>(path);
			if (tex == null)
			{
				return null;
			}

			try
			{
				var sprite = Sprite.Create(
					tex,
					new Rect(0f, 0f, tex.width, tex.height),
					new Vector2(0.5f, 0.5f),
					100f,
					0,
					SpriteMeshType.FullRect);
				sprite.name = path.Replace('/', '_') + "_Runtime";
				return sprite;
			}
			catch (System.Exception e)
			{
				Debug.LogWarning($"[MenuRuntimeFix] Sprite.Create failed {path}: {e.Message}");
				return null;
			}
		}

		private static void DisableTutorialOverlays()
		{
			var transforms = Object.FindObjectsOfType<Transform>(true);
			foreach (var t in transforms)
			{
				if (t == null) continue;
				// 只关菜单教学层，不要动 Gameplay 的 TutorialCanvas
				if (t.name == "UITutorialCanvas")
				{
					t.gameObject.SetActive(false);
				}
			}
		}

		private static void DisableBlockingCanvases()
		{
		}
	}

	public class MenuIconFixBootstrap : MonoBehaviour
	{
		private void Start()
		{
			StartCoroutine(Retry());
		}

		private void OnEnable()
		{
			UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
		}

		private void OnDisable()
		{
			UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
		}

		private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
		{
			MenuRuntimeFix.SanitizeShopDecor();
			MenuRuntimeFix.RestoreShopPurchaseButtons();
			MenuRuntimeFix.FixNavAndHudIcons();
			MenuRuntimeFix.FixShopPrices();
			MenuRuntimeFix.HideNoAdsAndSdkUi();
			StartCoroutine(Retry());
		}

		private IEnumerator Retry()
		{
			yield return null;
			MenuRuntimeFix.SanitizeShopDecor();
			MenuRuntimeFix.RestoreShopPurchaseButtons();
			MenuRuntimeFix.FixNavAndHudIcons();
			MenuRuntimeFix.FixShopPrices();
			MenuRuntimeFix.HideNoAdsAndSdkUi();
			yield return new WaitForSeconds(0.25f);
			MenuRuntimeFix.SanitizeShopDecor();
			MenuRuntimeFix.RestoreShopPurchaseButtons();
			MenuRuntimeFix.FixNavAndHudIcons();
			MenuRuntimeFix.FixShopPrices();
			MenuRuntimeFix.HideNoAdsAndSdkUi();
		}
	}
}
