using System;
using System.Collections;
using Level;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.GameplayTutorial
{
	/// <summary>
	/// 新手两步引导（必须两步都看得见）：
	/// 1) Knock everything down...（Balls）
	/// 2) Tap to shoot a ball!（手指）
	/// </summary>
	public class TutorialIntro : TutorialBase
	{
		[SerializeField]
		private GameObject hand;

		[SerializeField]
		private GameObject tapPanel;

		[SerializeField]
		private GameObject ballCountPanel;

		[SerializeField]
		private TutorialTint tint;

		private TutorialManager _manager;
		private Coroutine _routine;
		private int _phase; // 1 or 2
		private bool _clickLatch;

		public override void Play(TutorialManager manager, Action<int, int> onStageComplete)
		{
			_manager = manager;
			gameObject.SetActive(true);
			EnsureResolvedRefs();

			// 协程挂在 Manager 上：本节点被误关时不会把第二步掐掉
			if (_routine != null && _manager != null)
			{
				_manager.StopCoroutine(_routine);
				_routine = null;
			}

			_routine = _manager.StartCoroutine(RunTutorial());
		}

		public override bool ShouldPlay(LevelData levelData)
		{
			// 只看引导是否完成；Splash 会把关卡拉回 1，这里不再被 CurrentLevel=2 误伤
			return !TutorialProgress.IsIntroDone();
		}

		public Vector2 GetNormalizedPointOnTint(Vector2 screenPos)
		{
			return new Vector2(
				Screen.width > 0 ? screenPos.x / Screen.width : 0f,
				Screen.height > 0 ? screenPos.y / Screen.height : 0f);
		}

		private IEnumerator RunTutorial()
		{
			// 等 Loading 完全关掉再开始，避免“第一步很慢/被挡住”
			yield return WaitUntilLoadingGone();

			// ===== Step 1 =====
			_phase = 1;
			ApplyStep1Visuals();
			Debug.Log("[TutorialIntro] SHOW step1");
			yield return WaitStep(minSeconds: 1.2f, maxSeconds: 6f);

			// ===== Step 2 =====
			_phase = 2;
			ApplyStep2Visuals();
			Debug.Log("[TutorialIntro] SHOW step2");
			// 强制至少显示 1.5 秒，防止连点直接结束
			yield return WaitStep(minSeconds: 1.5f, maxSeconds: 20f);

			FinishTutorial();
		}

		private IEnumerator WaitUntilLoadingGone()
		{
			float guard = 0f;
			while (guard < 3f)
			{
				var loading = GameObject.Find("LoadingCanvas");
				if (loading == null || !loading.activeInHierarchy)
				{
					break;
				}

				guard += Time.unscaledDeltaTime;
				yield return null;
			}

			// 再等一帧让 HUD 布局稳定
			yield return null;
		}

		private void ApplyStep1Visuals()
		{
			EnsureResolvedRefs();
			SetActiveSafe(ballCountPanel, true);
			SetActiveSafe(tapPanel, false);
			SetActiveSafe(hand, false);
			SetTint(true);
			BringToFront(ballCountPanel);
		}

		private void ApplyStep2Visuals()
		{
			EnsureResolvedRefs();
			SetActiveSafe(ballCountPanel, false);
			SetActiveSafe(tapPanel, true);
			SetActiveSafe(hand, true);
			SetTint(false);
			BringToFront(tapPanel);
			BringToFront(hand);
			PlaceHandCenter();
		}

		private IEnumerator WaitStep(float minSeconds, float maxSeconds)
		{
			_clickLatch = false;
			// 清掉当前按住，避免上一步点击穿透
			while (IsPointerHeld())
			{
				yield return null;
			}

			float elapsed = 0f;
			bool armed = false;

			while (elapsed < maxSeconds)
			{
				elapsed += Time.unscaledDeltaTime;

				if (!armed)
				{
					if (!IsPointerHeld())
					{
						armed = true;
					}
				}
				else if (!_clickLatch && IsPointerDown())
				{
					_clickLatch = true;
				}

				if (_clickLatch && elapsed >= minSeconds)
				{
					// 等松开再切下一步，避免连跳
					while (IsPointerHeld())
					{
						yield return null;
					}
					yield break;
				}

				yield return null;
			}
		}

		private static bool IsPointerHeld()
		{
			if (Input.GetMouseButton(0))
			{
				return true;
			}

			return Input.touchCount > 0;
		}

		private static bool IsPointerDown()
		{
			if (Input.GetMouseButtonDown(0))
			{
				return true;
			}

			if (Input.touchCount > 0)
			{
				var p = Input.GetTouch(0).phase;
				return p == TouchPhase.Began;
			}

			return false;
		}

		private void EnsureResolvedRefs()
		{
			if (ballCountPanel == null)
			{
				var t = FindDeep(transform, "BallCountPanel");
				if (t != null) ballCountPanel = t.gameObject;
			}

			if (tapPanel == null)
			{
				var t = FindDeep(transform, "TapPanel");
				if (t != null) tapPanel = t.gameObject;
			}

			if (hand == null)
			{
				var t = FindDeep(transform, "TutorialHand");
				if (t != null) hand = t.gameObject;
			}

			if (tint == null)
			{
				tint = GetComponentInChildren<TutorialTint>(true);
			}
		}

		private void SetTint(bool on)
		{
			if (tint != null)
			{
				tint.gameObject.SetActive(on);
				tint.SetColor(new Color(0f, 0f, 0f, on ? 0.4f : 0f));
				tint.ClearOnClick();
				return;
			}

			var t = FindDeep(transform, "TutorialTint");
			if (t != null)
			{
				t.gameObject.SetActive(on);
				var img = t.GetComponent<Image>();
				if (img != null)
				{
					var c = img.color;
					c.a = on ? 0.4f : 0f;
					img.color = c;
					img.raycastTarget = false; // 不挡点击推进
				}
			}
		}

		private void PlaceHandCenter()
		{
			if (hand == null)
			{
				return;
			}

			var rt = hand.GetComponent<RectTransform>();
			if (rt == null)
			{
				return;
			}

			rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.45f);
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.anchoredPosition = Vector2.zero;
			rt.localScale = Vector3.one;
		}

		private static void BringToFront(GameObject go)
		{
			if (go == null)
			{
				return;
			}

			go.SetActive(true);
			go.transform.SetAsLastSibling();
			var cg = go.GetComponent<CanvasGroup>();
			if (cg != null)
			{
				cg.alpha = 1f;
				cg.interactable = true;
				cg.blocksRaycasts = false;
			}
		}

		private void FinishTutorial()
		{
			SetActiveSafe(ballCountPanel, false);
			SetActiveSafe(tapPanel, false);
			SetActiveSafe(hand, false);
			SetTint(false);
			TutorialProgress.SetIntroDone(true);
			_routine = null;
			_manager?.OnTutorialEnd();
			gameObject.SetActive(false);
			Debug.Log("[TutorialIntro] DONE both steps");
		}

		private static void SetActiveSafe(GameObject go, bool active)
		{
			if (go != null)
			{
				go.SetActive(active);
			}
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
				var f = FindDeep(root.GetChild(i), name);
				if (f != null)
				{
					return f;
				}
			}

			return null;
		}

		private void OnDestroy()
		{
			if (_routine != null && _manager != null)
			{
				_manager.StopCoroutine(_routine);
				_routine = null;
			}
		}
	}
}
