using System;
using System.Collections;
using System.Collections.Generic;
using Level;
using Service;
using UnityEngine;

namespace Gameplay.GameplayTutorial
{
	public class TutorialManager : ServiceMonoBehaviour
	{
		[SerializeField]
		private List<TutorialBase> tutorials;

		[SerializeField]
		private TutorialStagedLevel stagedLevelTutorial;

		private TutorialBase _activeTutorial;

		protected override void Awake()
		{
			ServiceLocator.Register(this);
			// 挂在 Awake：即使节点稍后才被激活，也不会错过 Loading 结束事件
			Scene.SceneHandler.OnLoadingDisappear -= OnLoadingDisappear;
			Scene.SceneHandler.OnLoadingDisappear += OnLoadingDisappear;
		}

		private void Start()
		{
			// 兜底：Loading 结束事件若已错过，下一帧再检一次
			StartCoroutine(DeferredCheck());
		}

		protected override void OnDestroy()
		{
			Scene.SceneHandler.OnLoadingDisappear -= OnLoadingDisappear;
			base.OnDestroy();
		}

		private void OnLoadingDisappear()
		{
			CheckTutorial();
		}

		private IEnumerator DeferredCheck()
		{
			yield return null;
			CheckTutorial();
			// Loading 最长再等一会儿
			float t = 0f;
			while (_activeTutorial == null && t < 2.5f)
			{
				t += Time.unscaledDeltaTime;
				CheckTutorial();
				if (_activeTutorial != null)
				{
					yield break;
				}
				yield return null;
			}
		}

		public void CheckTutorial()
		{
			if (_activeTutorial != null)
			{
				return;
			}

			EnsureTutorialsList();
			if (tutorials == null || tutorials.Count == 0)
			{
				Debug.LogWarning("[TutorialManager] tutorials list empty");
				return;
			}

			foreach (var tutorial in tutorials)
			{
				if (tutorial == null)
				{
					continue;
				}

				bool should;
				try
				{
					should = tutorial.ShouldPlay(null);
				}
				catch (Exception e)
				{
					Debug.LogWarning($"[TutorialManager] ShouldPlay failed on {tutorial.GetType().Name}: {e.Message}");
					continue;
				}

				if (!should)
				{
					continue;
				}

				EnsureTutorialCanvasActive(tutorial.transform);
				_activeTutorial = tutorial;
				tutorial.gameObject.SetActive(true);
				tutorial.Play(this, OnStepComplete);
				Debug.Log($"[TutorialManager] Playing {tutorial.GetType().Name}");
				return;
			}
		}

		public bool CheckStagedLevelTutorial(Action<int, int> onStageComplete)
		{
			if (stagedLevelTutorial == null || !stagedLevelTutorial.ShouldPlay(null))
			{
				return false;
			}

			EnsureTutorialCanvasActive(stagedLevelTutorial.transform);
			_activeTutorial = stagedLevelTutorial;
			stagedLevelTutorial.gameObject.SetActive(true);
			stagedLevelTutorial.Play(this, onStageComplete);
			return true;
		}

		public void OnTutorialEnd()
		{
			if (_activeTutorial != null)
			{
				_activeTutorial.gameObject.SetActive(false);
			}

			_activeTutorial = null;
			Debug.Log("[TutorialManager] Tutorial ended");
		}

		public bool AnyActiveTutorial()
		{
			return _activeTutorial != null;
		}

		private void OnStepComplete(int step, int total)
		{
			Debug.Log($"[TutorialManager] Step {step}/{total}");
		}

		private void EnsureTutorialsList()
		{
			if (tutorials != null && tutorials.Count > 0)
			{
				return;
			}

			tutorials = new List<TutorialBase>();
			var found = GetComponentsInChildren<TutorialBase>(true);
			foreach (var t in found)
			{
				if (t != null && !(t is TutorialStagedLevel))
				{
					tutorials.Add(t);
				}
			}

			// Intro 优先
			tutorials.Sort((a, b) =>
			{
				int ra = a is TutorialIntro ? 0 : 1;
				int rb = b is TutorialIntro ? 0 : 1;
				return ra.CompareTo(rb);
			});
		}

		private static void EnsureTutorialCanvasActive(Transform leaf)
		{
			var t = leaf;
			while (t != null)
			{
				if (!t.gameObject.activeSelf)
				{
					t.gameObject.SetActive(true);
				}

				if (t.name == "TutorialCanvas" || t.name == "UITutorialCanvas")
				{
					var canvas = t.GetComponent<Canvas>();
					if (canvas != null)
					{
						canvas.enabled = true;
						if (canvas.transform.localScale == Vector3.zero)
						{
							canvas.transform.localScale = Vector3.one;
						}
						if (canvas.sortingOrder < 100)
						{
							canvas.sortingOrder = 500;
						}
					}
					break;
				}

				t = t.parent;
			}
		}
	}
}
