using Service;
using UnityEngine;
using UnityEngine.UI;

namespace Menu.BottomNavigation
{
	public class BottomNavigationController : ServiceMonoBehaviour
	{
		[SerializeField]
		private CanvasScaler attachedScaler;

		[SerializeField]
		private BottomNavigationSmallItem[] smallItems;

		[SerializeField]
		private BottomNavigationBigItem[] bigItems;

		[SerializeField]
		private RectTransform[] separators;

		private int _selectedIndex = 1;

		private const float BigWidthRatio = 0.333f;

		private const float BigHeight = 304f;

		private const float SmallHeight = 227f;

		private const float SeparatorWidth = 9f;

		private const int ItemCount = 3;

		private RectTransform _contentRoot;

		private void Start()
		{
			Menu.MenuRuntimeFix.FixShopRewardIcons();
			CacheContentRoot();
			SetSelection((int)PageType.Home);
		}

		private void OnEnable()
		{
			CacheContentRoot();
		}

		private void LateUpdate()
		{
			// 分辨率/安全区变化后补一次铺满
			if (_contentRoot != null && _contentRoot.hasChanged)
			{
				_contentRoot.hasChanged = false;
				Fit();
			}
		}

		public void SetSelection(int index)
		{
			_selectedIndex = Mathf.Clamp(index, 0, ItemCount - 1);
			Fit();
		}

		private void CacheContentRoot()
		{
			if (_contentRoot != null)
			{
				return;
			}

			if (bigItems != null)
			{
				foreach (var big in bigItems)
				{
					if (big != null && big.rectTransform != null && big.rectTransform.parent != null)
					{
						_contentRoot = big.rectTransform.parent as RectTransform;
						return;
					}
				}
			}

			var content = transform.Find("Content");
			if (content != null)
			{
				_contentRoot = content as RectTransform;
			}
		}

		private void Fit()
		{
			CacheContentRoot();
			Canvas.ForceUpdateCanvases();

			if (bigItems == null || smallItems == null)
			{
				return;
			}

			// 显隐：选中用 Big，其余用 Small
			for (int i = 0; i < ItemCount; i++)
			{
				bool selected = i == _selectedIndex;
				if (i < bigItems.Length && bigItems[i] != null)
				{
					bigItems[i].gameObject.SetActive(selected);
					if (selected)
					{
						bigItems[i].PlaySelectAnimation();
					}
				}

				if (i < smallItems.Length && smallItems[i] != null)
				{
					smallItems[i].gameObject.SetActive(!selected);
				}
			}

			float totalWidth = ResolveContentWidth();
			if (totalWidth < 1f)
			{
				return;
			}

			float bigW = totalWidth * BigWidthRatio;
			float sepW = SeparatorWidth;
			int sepCount = ItemCount - 1;
			float smallW = (totalWidth - bigW - sepW * sepCount) / (ItemCount - 1);
			if (smallW < 1f)
			{
				smallW = (totalWidth - bigW) / (ItemCount - 1);
				sepW = 0f;
			}

			float x = -totalWidth * 0.5f;
			int sepIndex = 0;

			for (int i = 0; i < ItemCount; i++)
			{
				bool selected = i == _selectedIndex;
				float w = selected ? bigW : smallW;
				float h = selected ? BigHeight : SmallHeight;
				RectTransform rt = null;

				if (selected && i < bigItems.Length && bigItems[i] != null)
				{
					rt = bigItems[i].rectTransform != null
						? bigItems[i].rectTransform
						: bigItems[i].transform as RectTransform;
				}
				else if (!selected && i < smallItems.Length && smallItems[i] != null)
				{
					rt = smallItems[i].rectTransform != null
						? smallItems[i].rectTransform
						: smallItems[i].transform as RectTransform;
				}

				if (rt != null)
				{
					rt.anchorMin = new Vector2(0.5f, 0f);
					rt.anchorMax = new Vector2(0.5f, 0f);
					rt.pivot = new Vector2(0.5f, 0f);
					rt.sizeDelta = new Vector2(w, h);
					rt.anchoredPosition = new Vector2(x + w * 0.5f, 0f);
					StretchItemBackground(rt);
				}

				x += w;

				if (i < ItemCount - 1)
				{
					PlaceSeparator(sepIndex, x + sepW * 0.5f, sepW);
					sepIndex++;
					x += sepW;
				}
			}

			// 多余分隔线隐藏
			if (separators != null)
			{
				for (int s = sepIndex; s < separators.Length; s++)
				{
					if (separators[s] != null)
					{
						separators[s].gameObject.SetActive(false);
					}
				}
			}

			// 选中商店时恢复 ShopBig 图标（避免被旧清理逻辑关掉）
			Menu.MenuRuntimeFix.FixNavShopIcons();
		}

		private float ResolveContentWidth()
		{
			if (_contentRoot != null)
			{
				float w = _contentRoot.rect.width;
				if (w > 1f)
				{
					return w;
				}
			}

			var panel = transform as RectTransform;
			if (panel != null && panel.rect.width > 1f)
			{
				return panel.rect.width;
			}

			if (attachedScaler != null)
			{
				return attachedScaler.referenceResolution.x;
			}

			return 1125f;
		}

		private void PlaceSeparator(int index, float centerX, float width)
		{
			if (separators == null || index < 0 || index >= separators.Length || separators[index] == null)
			{
				return;
			}

			var sep = separators[index];
			sep.gameObject.SetActive(width > 0.5f);
			sep.anchorMin = new Vector2(0.5f, 0f);
			sep.anchorMax = new Vector2(0.5f, 0f);
			sep.pivot = new Vector2(0.5f, 0f);
			sep.sizeDelta = new Vector2(Mathf.Max(width, 4f), SmallHeight * 0.45f);
			sep.anchoredPosition = new Vector2(centerX, SmallHeight * 0.28f);
		}

		/// <summary>
		/// 把每个 Tab 里的 BottomBG 横向拉满，去掉左右留白缝。
		/// </summary>
		private static void StretchItemBackground(RectTransform itemRoot)
		{
			if (itemRoot == null)
			{
				return;
			}

			var images = itemRoot.GetComponentsInChildren<Transform>(true);
			foreach (var t in images)
			{
				if (t == null || t.name != "BottomBG")
				{
					continue;
				}

				var rt = t as RectTransform;
				if (rt == null)
				{
					continue;
				}

				rt.anchorMin = new Vector2(0f, 0f);
				rt.anchorMax = new Vector2(1f, 0f);
				rt.pivot = new Vector2(0.5f, 0f);
				// 原 sizeDelta.x=-70 造成左右缺口，改为铺满并略微重叠避免接缝
				rt.sizeDelta = new Vector2(4f, rt.sizeDelta.y > 1f ? rt.sizeDelta.y : 183f);
				rt.anchoredPosition = new Vector2(0f, rt.anchoredPosition.y);
			}
		}

		private void ResetAll()
		{
			Fit();
		}
	}
}
