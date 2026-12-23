using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Ads;
using Gameplay.Objects;
using Gameplay.UI;
using Level;
using Service;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay
{
	public class GameController : ServiceMonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass40_0
		{
			public bool step1Complete;

			internal void _003CPlayStagedLevelStartAnimationRoutine_003Eb__0(int step, int total)
			{
			}

			internal bool _003CPlayStagedLevelStartAnimationRoutine_003Eb__1()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass41_0
		{
			public GameController _003C_003E4__this;

			public bool poolReady;

			public int rocketCount;

			public List<BaseObject> sharedPool;

			public List<(GameObject go, OpeningRocket rocket)> instances;

			internal void _003CPlayOpeningRocketRoutine_003Eb__0()
			{
			}

			internal bool _003CPlayOpeningRocketRoutine_003Eb__1()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CFinishStageTransitionAfterRocket_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameController _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CFinishStageTransitionAfterRocket_003Ed__43(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetOwnersTouchingTable_003Ed__55 : IEnumerable<IContactNodeOwner>, IEnumerable, IEnumerator<IContactNodeOwner>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private IContactNodeOwner _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private Table table;

			public Table _003C_003E3__table;

			public GameController _003C_003E4__this;

			private List<BaseObject> _003CliveObjects_003E5__2;

			private int _003Ci_003E5__3;

			IContactNodeOwner IEnumerator<IContactNodeOwner>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetOwnersTouchingTable_003Ed__55(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<IContactNodeOwner> IEnumerable<IContactNodeOwner>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CPlayOpeningRocketRoutine_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameController _003C_003E4__this;

			private _003C_003Ec__DisplayClass41_0 _003C_003E8__1;

			private int _003Ci_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CPlayOpeningRocketRoutine_003Ed__41(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CPlayStagedLevelStartAnimationRoutine_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameController _003C_003E4__this;

			private _003C_003Ec__DisplayClass40_0 _003C_003E8__1;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CPlayStagedLevelStartAnimationRoutine_003Ed__40(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CRunPostLoadingGameplayReveal_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameController _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CRunPostLoadingGameplayReveal_003Ed__38(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CTransitToNextStage_003Ed__66 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameController _003C_003E4__this;

			public Action onComplete;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CTransitToNextStage_003Ed__66(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CWaitForActiveTutorialsToFinish_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CWaitForActiveTutorialsToFinish_003Ed__39(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const int RocketPerPrelevel = 3;

		[SerializeField]
		private Cannon cannon;

		[SerializeField]
		private RectTransform topPanelRootTransform;

		[SerializeField]
		private BallSignController ballSignController;

		[SerializeField]
		private GameplaySettingsController gameplaySettingsController;

		[SerializeField]
		private GameObject backgroundPrefab;

		[SerializeField]
		private GameObject ground;

		[SerializeField]
		private Transform stagesRoot;

		[SerializeField]
		private Animator stageSignAnimator;

		[SerializeField]
		private TMP_Text stageSignText;

		[SerializeField]
		private AnimationCurve stageScaleDownCurve;

		[SerializeField]
		private AnimationCurve stageScaleUpCurve;

		[SerializeField]
		private GameObject openingRocketPrefab;

		[SerializeField]
		private Image boosterTint;

		private const int BallPoolSize = 5;

		private const float FrontLayerDepth = 0.5f;

		public const float OpeningRocketSpawnInterval = 0.1f;

		private const int SkipMenuLevelLimit = 19;

		private const float OutOfMovesForceFailDelay = 1.25f;

		private readonly List<Ball> _liveBalls = new List<Ball>();

		private LevelStage _currentStage;

		private LevelData _levelData;

		private int _remainingMoves;

		private float _outOfMovesTime;

		private bool _gameplayLocked;

		private int _levelIndex;

		private int _endBlockerCount;

		private int _externalEndBlocker;

		private bool _levelStarted;

		private int _shotsFired;

		private Dictionary<int, Table> _tablesById = new Dictionary<int, Table>();

		private readonly List<BaseObject> _spawnedObjects = new List<BaseObject>();

		private readonly Dictionary<int, float> _spawnPhysY = new Dictionary<int, float>();

		/// <summary>掉落离桌后的时间戳，用于沙地滚动一会儿再消失。</summary>
		private readonly Dictionary<int, float> _fallenAtTime = new Dictionary<int, float>();

		/// <summary>掉到沙地后允许滚动的秒数，随后隐藏。</summary>
		private const float FallenDespawnDelay = 2.25f;

		/// <summary>相对桌面至少低这么多才算掉到沙地（可消失）。</summary>
		private const float SandBelowTable = 0.75f;

		/// <summary>罐头底边相对桌面的容差：仍接触台面（含躺倒）不算清除。</summary>
		private const float OnTableBottomSlop = 0.45f;

		private float _tableTopY = 3f;

		private float _groundClearY = 1.25f;

		private float _pendingWinTime = -1f;

		private const float WinSettleDelay = 1.1f;

		private int _lastLoggedRemaining = -1;

		private bool _endSequenceStarted;

		private bool _prelevelRocketSelected;

		private int _activeStreakCount;

		private int _currentStageIndex;

		private GameplayAnalyticsHelper _analyticsHelper;

		private string _collectionName;

		private int _collectionVersion;

		[NonSerialized]
		public float TableEndLineZ;

		private ObjectData _objectCatalog;

		private Transform _runtimeStageRoot;

		private void Start()
		{
			ServiceLocator.Register(this);
			EnsureSceneVisible();
			WarmupPopupController();
			_objectCatalog = Resources.Load<ObjectData>("ObjectData");
			if (_objectCatalog == null)
			{
				UnityEngine.Debug.LogError("[GameController] Resources/ObjectData.asset missing");
			}
			int level = Mathf.Max(1, PlayerPrefs.GetInt("CurrentLevel", 1));
			LoadLevel(level);
			if (cannon != null)
			{
				cannon.InitializeBallPool(BallPoolSize);
			}
		}

		private static void WarmupPopupController()
		{
			var popups = UnityEngine.Object.FindObjectOfType<Popups.PopupController>(true);
			if (popups == null)
			{
				return;
			}

			popups.gameObject.SetActive(true);
			ServiceLocator.Register(typeof(Popups.PopupController), popups);

			// 只关顶层弹窗根节点；内部同级 UI 在各自 Prepare 里按场景启用
			foreach (var bp in popups.GetComponentsInChildren<Popups.BasePopup>(true))
			{
				if (bp != null && bp.transform.parent == popups.transform)
				{
					bp.gameObject.SetActive(false);
				}
			}

			foreach (Transform t in popups.GetComponentsInChildren<Transform>(true))
			{
				if (t != null && t.name == "Tint" && t.parent == popups.transform)
				{
					t.gameObject.SetActive(false);
				}
			}
		}

		private void EnsureSceneVisible()
		{
			if (topPanelRootTransform != null)
			{
				topPanelRootTransform.gameObject.SetActive(true);
			}
			if (ground != null)
			{
				ground.SetActive(true);
			}
			if (stagesRoot != null)
			{
				stagesRoot.gameObject.SetActive(true);
			}

			// 还原工程：ShadowPlane 挂在 scale=1000 的 Ground 下，且 URP 阴影 shader 是空壳，会整屏刷白
			DisableNamedObjects("ShadowPlane");

			// 场景里已有 Sky/BG 精灵时不要再叠一层 prefab
			if (GameObject.Find("Sky") == null && GameObject.Find("BG") == null)
			{
				EnsureBackground();
			}

			// 修复还原场景里 Canvas scale=0 的残留
			foreach (var canvas in UnityEngine.Object.FindObjectsOfType<Canvas>(true))
			{
				if (canvas != null && canvas.transform.localScale == Vector3.zero)
				{
					canvas.transform.localScale = Vector3.one;
				}
			}

			var cam = UnityEngine.Camera.main;
			if (cam != null)
			{
				cam.clearFlags = CameraClearFlags.SolidColor;
				cam.backgroundColor = new Color(0.45f, 0.72f, 0.95f, 1f);
			}

			if (UnityEngine.Object.FindObjectOfType<UnityEngine.Light>() == null)
			{
				var lightGo = new GameObject("RuntimeDirectionalLight");
				var light = lightGo.AddComponent<UnityEngine.Light>();
				light.type = LightType.Directional;
				light.intensity = 1.1f;
				lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
			}
		}

		private static void DisableNamedObjects(string objectName)
		{
			var all = UnityEngine.Object.FindObjectsOfType<Transform>(true);
			foreach (var t in all)
			{
				if (t != null && t.name == objectName)
				{
					t.gameObject.SetActive(false);
				}
			}
		}

		private void EnsureBackground()
		{
			if (GameObject.Find("GameplayBG") != null)
			{
				return;
			}
			if (backgroundPrefab == null)
			{
				return;
			}
			var bg = UnityEngine.Object.Instantiate(backgroundPrefab);
			bg.name = "GameplayBG";
		}

		private void OnGameplayExposed()
		{
		}

		[IteratorStateMachine(typeof(_003CRunPostLoadingGameplayReveal_003Ed__38))]
		private IEnumerator RunPostLoadingGameplayReveal()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWaitForActiveTutorialsToFinish_003Ed__39))]
		private IEnumerator WaitForActiveTutorialsToFinish()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CPlayStagedLevelStartAnimationRoutine_003Ed__40))]
		private IEnumerator PlayStagedLevelStartAnimationRoutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CPlayOpeningRocketRoutine_003Ed__41))]
		private IEnumerator PlayOpeningRocketRoutine()
		{
			return null;
		}

		private bool TrySpawnOpeningRocket(int index, int totalCount, Func<BaseObject> targetSelector, out GameObject rocketGo, out OpeningRocket rocket)
		{
			rocketGo = null;
			rocket = null;
			return false;
		}

		[IteratorStateMachine(typeof(_003CFinishStageTransitionAfterRocket_003Ed__43))]
		private IEnumerator FinishStageTransitionAfterRocket()
		{
			return null;
		}

		private static List<BaseObject> BuildFrontLayerObjectCandidates(List<BaseObject> live)
		{
			return null;
		}

		private void AfterLevelSetup()
		{
		}

		private void AfterStageSetup()
		{
		}

		private void Update()
		{
			if (!_levelStarted)
			{
				return;
			}

			CheckForFail();
			if (!_gameplayLocked && _shotsFired > 0 && _remainingMoves >= 0)
			{
				CheckForComplete();
			}
			if (!_gameplayLocked && _pendingWinTime > 0f && Time.time >= _pendingWinTime)
			{
				_pendingWinTime = -1f;
				WinLevel();
			}

			if (_gameplayLocked || cannon == null)
			{
				return;
			}

			// 全屏 Image 常让 IsPointerOverGameObject 恒为 true，只在点到按钮时挡射击
			if (IsPointerOverBlockingUi())
			{
				return;
			}

			if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
			{
				OnClick();
			}
		}

		private static bool IsPointerOverBlockingUi()
		{
			var es = UnityEngine.EventSystems.EventSystem.current;
			if (es == null)
			{
				return false;
			}

			var ped = new UnityEngine.EventSystems.PointerEventData(es)
			{
				position = Input.mousePosition
			};
			if (Input.touchCount > 0)
			{
				ped.position = Input.GetTouch(0).position;
			}

			var results = new List<UnityEngine.EventSystems.RaycastResult>();
			es.RaycastAll(ped, results);
			foreach (var r in results)
			{
				if (r.gameObject == null) continue;
				if (r.gameObject.GetComponent<Button>() != null ||
				    r.gameObject.GetComponentInParent<Button>() != null ||
				    r.gameObject.GetComponent<FlowButton>() != null ||
				    r.gameObject.GetComponentInParent<FlowButton>() != null)
				{
					return true;
				}
			}
			return false;
		}

		private void FixedUpdate()
		{
		}

		public void LoadLevel(int levelIndex)
		{
			_levelIndex = Mathf.Max(1, levelIndex);
			PlayerPrefs.SetInt("CurrentLevel", _levelIndex);
			_levelData = Gameplay.Level.LevelLoader.GetLevel(_levelIndex);
			if (_levelData == null)
			{
				UnityEngine.Debug.LogError($"[GameController] Level {_levelIndex} load failed");
				return;
			}

			_remainingMoves = Mathf.Max(1, _levelData.moveCount);
			_currentStageIndex = 0;
			_levelStarted = true;
			_gameplayLocked = false;
			_shotsFired = 0;
			_outOfMovesTime = 0f;
			_pendingWinTime = -1f;
			_endSequenceStarted = false;
			_lastLoggedRemaining = -1;
			ClearBuiltStages();
			BuildStageFromData(0);

			if (ballSignController != null)
			{
				ballSignController.Init(_levelData);
				ballSignController.UpdateRemainingMoves(_remainingMoves);
			}
			if (gameplaySettingsController != null)
			{
				gameplaySettingsController.Init(_levelData);
			}

			UpdateStageSign();

			// 新手教程（首次第 1 关）— 尽快弹出，不要多等
			var tm = Service.ServiceLocator.Get<Gameplay.GameplayTutorial.TutorialManager>()
			         ?? UnityEngine.Object.FindObjectOfType<Gameplay.GameplayTutorial.TutorialManager>(true);
			if (tm != null)
			{
				var canvas = tm.transform;
				while (canvas != null && canvas.name != "TutorialCanvas")
				{
					canvas = canvas.parent;
				}
				if (canvas != null)
				{
					canvas.gameObject.SetActive(true);
				}
				tm.CheckTutorial();
			}
			else
			{
				StartCoroutine(StartTutorialsNextFrame());
			}
			UnityEngine.Debug.Log($"[GameController] Loaded level {_levelIndex}, moves={_remainingMoves}, stages={_levelData.GetStageCount()}");
		}

		private System.Collections.IEnumerator StartTutorialsNextFrame()
		{
			yield return null;
			var tm = Service.ServiceLocator.Get<Gameplay.GameplayTutorial.TutorialManager>()
			         ?? UnityEngine.Object.FindObjectOfType<Gameplay.GameplayTutorial.TutorialManager>(true);
			if (tm != null)
			{
				var canvas = tm.transform;
				while (canvas != null && canvas.name != "TutorialCanvas")
				{
					canvas = canvas.parent;
				}
				if (canvas != null)
				{
					canvas.gameObject.SetActive(true);
				}
				tm.CheckTutorial();
			}
		}

		private static void DisableTutorialOverlays()
		{
			// 仅关掉菜单侧教学画布；Gameplay 的 TutorialCanvas 由 TutorialManager 管理
			string[] names = { "UITutorialCanvas" };
			var transforms = UnityEngine.Object.FindObjectsOfType<Transform>(true);
			foreach (var t in transforms)
			{
				if (t == null) continue;
				foreach (var n in names)
				{
					if (t.name == n)
					{
						t.gameObject.SetActive(false);
					}
				}
			}
		}

		private IEnumerator UnlockPhysicsAfterDelay(float delay)
		{
			yield return new WaitForSeconds(delay);
			UnlockAllObjectPhysics();
		}

		private void UnlockAllObjectPhysics()
		{
			if (_runtimeStageRoot == null)
			{
				return;
			}
			var objects = _runtimeStageRoot.GetComponentsInChildren<BaseObject>(true);
			foreach (var obj in objects)
			{
				if (obj == null)
				{
					continue;
				}
				// 从桌子下解开父子关系，避免世界坐标被父节点绑死导致无法判定掉落
				if (obj.transform.parent != _runtimeStageRoot)
				{
					obj.transform.SetParent(_runtimeStageRoot, true);
				}
				obj.SetPhysicsActive(true);
			}
			// 解冻后再记一次生成高度，避免初始姿态不准
			foreach (var obj in _spawnedObjects)
			{
				if (obj != null)
				{
					_spawnPhysY[obj.GetInstanceID()] = GetPhysicsPosition(obj).y;
				}
			}
		}

		private int CountRemainingObjects(bool deactivateFallen)
		{
			if (_runtimeStageRoot == null)
			{
				return 0;
			}

			// 只用生成时登记的罐头，避免误算
			if (_spawnedObjects.Count == 0)
			{
				_spawnedObjects.AddRange(_runtimeStageRoot.GetComponentsInChildren<BaseObject>(true));
			}

			int remaining = 0;
			for (int i = 0; i < _spawnedObjects.Count; i++)
			{
				var o = _spawnedObjects[i];
				if (o == null)
				{
					continue;
				}
				if (!o.gameObject.activeInHierarchy)
				{
					continue;
				}

				int id = o.GetInstanceID();
				bool cleared = IsObjectCleared(o);
				if (!cleared)
				{
					// 仍在桌上：清掉误记的掉落计时，恢复状态
					_fallenAtTime.Remove(id);
					if (o.BeingDestroyed)
					{
						o.BeingDestroyed = false;
						if (o.rb != null)
						{
							o.rb.drag = 0f;
							o.rb.angularDrag = 0f;
						}
					}
					remaining++;
					continue;
				}

				// 已离桌：计胜利用，但不立刻藏
				o.BeingDestroyed = true;
				if (!deactivateFallen)
				{
					continue;
				}

				// 只有明确掉到沙地高度后才开始「滚动后消失」；桌上躺着/刚被撞飞的不要消
				if (!IsObjectOnSand(o))
				{
					_fallenAtTime.Remove(id);
					continue;
				}

				if (!_fallenAtTime.ContainsKey(id))
				{
					_fallenAtTime[id] = Time.time;
				}

				float fallenFor = Time.time - _fallenAtTime[id];
				if (o.rb != null && fallenFor > 0.75f)
				{
					o.rb.drag = Mathf.Max(o.rb.drag, 1.5f);
					o.rb.angularDrag = Mathf.Max(o.rb.angularDrag, 1.5f);
				}

				if (fallenFor >= FallenDespawnDelay)
				{
					DespawnFallenObject(o);
				}
			}
			return remaining;
		}

		/// <summary>是否已经落到桌面以下足够深（沙地），才允许延迟消失。</summary>
		private bool IsObjectOnSand(BaseObject o)
		{
			float lowest = GetObjectLowestY(o);
			float sandY = _tableTopY - SandBelowTable;
			if (_tablesById.Count > 0)
			{
				float lowestTop = _tableTopY;
				foreach (var kv in _tablesById)
				{
					var table = kv.Value;
					if (table == null) continue;
					if (TryGetTableSurface(table, out float top, out _, out _, out _))
					{
						lowestTop = Mathf.Min(lowestTop, top);
					}
				}
				sandY = lowestTop - SandBelowTable;
			}

			return lowest < sandY || lowest < _groundClearY + 0.15f;
		}

		private static void DespawnFallenObject(BaseObject o)
		{
			if (o == null)
			{
				return;
			}

			o.BeingDestroyed = true;
			if (o.rb != null)
			{
				o.rb.velocity = Vector3.zero;
				o.rb.angularVelocity = Vector3.zero;
				o.rb.isKinematic = true;
			}
			o.gameObject.SetActive(false);
		}

		/// <summary>
		/// 场景木牌 StageText：显示当前关卡号（原序列化类型是 TextMeshPro，场景实际是 UGUI，需用 TMP_Text）。
		/// </summary>
		private void UpdateStageSign()
		{
			EnsureStageSignText();
			if (stageSignText == null)
			{
				return;
			}

			stageSignText.gameObject.SetActive(true);
			stageSignText.text = $"第{_levelIndex}关";
			stageSignText.ForceMeshUpdate(true);

			if (stageSignAnimator != null)
			{
				stageSignAnimator.enabled = true;
			}
		}

		private void EnsureStageSignText()
		{
			if (stageSignText != null)
			{
				return;
			}

			// 序列化类型曾不匹配导致引用丢失时，按节点名找回
			var transforms = UnityEngine.Object.FindObjectsOfType<Transform>(true);
			foreach (var t in transforms)
			{
				if (t == null || t.name != "StageText")
				{
					continue;
				}

				stageSignText = t.GetComponent<TMP_Text>();
				if (stageSignText != null)
				{
					return;
				}
			}
		}

		private static Vector3 GetPhysicsPosition(BaseObject o)
		{
			// 预制体刚体在子节点 Wrapper 上，根节点不会跟着掉落
			if (o.rb != null)
			{
				return o.rb.position;
			}
			if (o.meshRenderer != null)
			{
				return o.meshRenderer.bounds.center;
			}
			return o.transform.position;
		}

		private static float GetObjectLowestY(BaseObject o)
		{
			float lowest = GetPhysicsPosition(o).y;
			bool any = false;

			if (o.meshRenderer != null)
			{
				lowest = o.meshRenderer.bounds.min.y;
				any = true;
			}

			var cols = o.GetComponentsInChildren<Collider>(true);
			foreach (var c in cols)
			{
				if (c == null || !c.enabled || c.isTrigger)
				{
					continue;
				}
				lowest = any ? Mathf.Min(lowest, c.bounds.min.y) : c.bounds.min.y;
				any = true;
			}

			return lowest;
		}

		private static Vector3 GetPhysicsUp(BaseObject o)
		{
			if (o.rb != null)
			{
				return o.rb.transform.up;
			}
			return o.transform.up;
		}

		/// <summary>
		/// 仍在桌上（站着或躺着）→ 未清除；离开台面/掉到桌下/飞出水平范围才算打倒。
		/// 双桌关（如第4关）台面 XZ 不能扩太大，否则两桌中间夹缝里的罐会被误判为「仍在桌上」。
		/// </summary>
		private bool IsObjectCleared(BaseObject o)
		{
			Vector3 p = GetPhysicsPosition(o);
			float lowest = GetObjectLowestY(o);

			// 刚体中心已明显低于全局桌面 → 已离桌（防止错误底边把胜利卡死）
			if (p.y < _tableTopY - SandBelowTable)
			{
				return true;
			}
			if (lowest < _groundClearY)
			{
				return true;
			}

			if (_tablesById.Count == 0)
			{
				return lowest < _groundClearY;
			}

			foreach (var kv in _tablesById)
			{
				var table = kv.Value;
				if (table == null)
				{
					continue;
				}

				if (!TryGetTableSurface(table, out float tableTop, out float halfW, out float halfD, out Vector3 center))
				{
					continue;
				}

				bool inXZ = Mathf.Abs(p.x - center.x) <= halfW && Mathf.Abs(p.z - center.z) <= halfD;
				if (!inXZ)
				{
					continue;
				}

				// 已掉到该桌台面以下（夹缝 / 桌底 / 沙地），不算这张桌子上的剩余
				if (p.y < tableTop - SandBelowTable)
				{
					continue;
				}

				// 底边还贴着/压在桌面上 → 明确还在桌上
				if (lowest >= tableTop - OnTableBottomSlop)
				{
					return false;
				}

				// 躺在桌上：中心仍在台面附近，底边未掉到桌下太深
				if (p.y >= tableTop - 0.25f && lowest >= tableTop - 0.9f)
				{
					return false;
				}
			}

			// 已不在任何桌面支撑范围内
			return true;
		}

		private static bool TryGetTableSurface(Table table, out float tableTop, out float halfW, out float halfD, out Vector3 center)
		{
			tableTop = 0f;
			halfW = 1.5f;
			halfD = 1.2f;
			center = table.transform.position;

			var box = table.GetComponent<BoxCollider>();
			if (box != null)
			{
				Bounds b = box.bounds;
				tableTop = b.max.y;
				// 只略扩边缘；第4关两桌很近，扩太大两桌足迹会粘成一片
				halfW = b.extents.x + 0.12f;
				halfD = b.extents.z + 0.12f;
				center = new Vector3(b.center.x, tableTop, b.center.z);
				return true;
			}

			tableTop = table.transform.position.y;
			halfW = 2.0f;
			halfD = 1.6f;
			center = table.transform.position;
			return true;
		}

		private void BuildStageFromData(int stageIndex)
		{
			if (_levelData == null || _levelData.stages == null || stageIndex < 0 || stageIndex >= _levelData.stages.Count)
			{
				return;
			}

			var stage = _levelData.stages[stageIndex];
			if (_runtimeStageRoot != null)
			{
				UnityEngine.Object.Destroy(_runtimeStageRoot.gameObject);
			}

			var root = new GameObject($"RuntimeStage_{stageIndex}");
			_runtimeStageRoot = root.transform;
			if (stagesRoot != null)
			{
				_runtimeStageRoot.SetParent(stagesRoot, false);
			}

			if (_objectCatalog == null)
			{
				_objectCatalog = Resources.Load<ObjectData>("ObjectData");
			}

			_tablesById.Clear();
			_spawnedObjects.Clear();
			_spawnPhysY.Clear();
			_fallenAtTime.Clear();
			_tableTopY = 2.5f;
			_groundClearY = 0.75f;
			bool tableTopSet = false;
			int spawned = 0;
			if (stage.tables != null && _objectCatalog != null && _objectCatalog.tablePrefab != null)
			{
				foreach (var table in stage.tables)
				{
					if (table == null) continue;
					var go = UnityEngine.Object.Instantiate(_objectCatalog.tablePrefab, _runtimeStageRoot);
					go.name = $"Table_{table.id}";
					go.transform.localPosition = new Vector3(table.pos.x, table.pos.y, table.pos.z);
					go.transform.localRotation = new Quaternion(table.rot.x, table.rot.y, table.rot.z, table.rot.w);
					go.transform.localScale = new Vector3(
						Mathf.Max(0.01f, table.scl.x),
						Mathf.Max(0.01f, table.scl.y),
						Mathf.Max(0.01f, table.scl.z));
					var tableComp = go.GetComponent<Table>();
					if (tableComp != null)
					{
						tableComp.LoadDataFromLevel(table);
						_tablesById[table.id] = tableComp;
						float top;
						float bottom;
						var box = go.GetComponent<BoxCollider>();
						if (box != null)
						{
							top = box.bounds.max.y;
							bottom = box.bounds.min.y;
						}
						else
						{
							top = go.transform.position.y + 0.3f;
							bottom = go.transform.position.y - 0.3f;
						}
						_tableTopY = tableTopSet ? Mathf.Max(_tableTopY, top) : top;
						_groundClearY = Mathf.Min(_groundClearY, bottom - 0.1f);
						tableTopSet = true;
					}
					spawned++;
				}
			}

			if (stage.objects != null)
			{
				foreach (var obj in stage.objects)
				{
					if (obj == null) continue;
					GameObject prefab = null;
					if (_objectCatalog != null)
					{
						prefab = _objectCatalog.Get(obj.type, obj.size);
					}

					if (prefab == null)
					{
						UnityEngine.Debug.LogWarning($"[GameController] Missing prefab for {obj.type} size={obj.size}");
						continue;
					}

					Transform parent = _runtimeStageRoot;
					if (_tablesById.TryGetValue(obj.tableId, out var parentTable) && parentTable != null)
					{
						parent = parentTable.transform;
					}

					var go = UnityEngine.Object.Instantiate(prefab, parent);
					go.name = $"{obj.type}_{spawned}";
					// JSON 中 pos 相对所属桌子
					go.transform.localPosition = new Vector3(obj.pos.x, obj.pos.y, obj.pos.z);
					go.transform.localRotation = new Quaternion(obj.rot.x, obj.rot.y, obj.rot.z, obj.rot.w);
					var baseObj = go.GetComponent<BaseObject>();
					if (baseObj != null)
					{
						baseObj.Initialize(obj);
						baseObj.SetPhysicsActive(false);
						_spawnedObjects.Add(baseObj);
						_spawnPhysY[baseObj.GetInstanceID()] = GetPhysicsPosition(baseObj).y;
					}
					spawned++;
				}
			}

			UnityEngine.Debug.Log(
				$"[GameController] Spawned cans={_spawnedObjects.Count}, tableTopY={_tableTopY:F2}, groundClearY={_groundClearY:F2}");
		}

		public LevelStage LoadStage(int stageIndex)
		{
			return null;
		}

		public void ClearBuiltStages()
		{
			_spawnedObjects.Clear();
			_spawnPhysY.Clear();
			_fallenAtTime.Clear();
			if (_runtimeStageRoot != null)
			{
				UnityEngine.Object.Destroy(_runtimeStageRoot.gameObject);
				_runtimeStageRoot = null;
			}
		}

		public int GetStageCount()
		{
			return 0;
		}

		public int GetLevelIndex()
		{
			return 0;
		}

		public LevelData GetLevelData()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetOwnersTouchingTable_003Ed__55))]
		public IEnumerable<IContactNodeOwner> GetOwnersTouchingTable(Table table)
		{
			return null;
		}

		private List<BaseObject> GetLiveObjects()
		{
			return null;
		}

		private int GetRemainingObjectCount()
		{
			return 0;
		}

		private float GetRemainingObjectMass()
		{
			return 0f;
		}

		private List<Table> GetTables()
		{
			return null;
		}

		public void DestroyObject(BaseObject objectToDestroy)
		{
		}

		private void SetObjectMasses()
		{
		}

		private void PositionBackGroundCollider()
		{
		}

		public void UpdateRemainingMoves()
		{
			if (ballSignController != null)
			{
				ballSignController.UpdateRemainingMoves(_remainingMoves);
			}
		}

		public void AddToLiveBalls(Ball ball)
		{
			if (ball != null && !_liveBalls.Contains(ball))
			{
				_liveBalls.Add(ball);
			}
		}

		public void RemoveFromLiveBalls(Ball ball)
		{
			if (ball != null)
			{
				_liveBalls.Remove(ball);
			}
		}

		public void OnClick()
		{
			if (_gameplayLocked || _remainingMoves <= 0 || cannon == null)
			{
				return;
			}

			if (cannon.TryShoot(out Ball ball))
			{
				_remainingMoves--;
				_shotsFired++;
				if (_shotsFired == 1)
				{
					UnlockAllObjectPhysics();
				}
				if (ball != null)
				{
					AddToLiveBalls(ball);
				}
				UpdateRemainingMoves();
				if (_remainingMoves <= 0)
				{
					_outOfMovesTime = Time.time;
				}
			}
		}

		[IteratorStateMachine(typeof(_003CTransitToNextStage_003Ed__66))]
		private IEnumerator TransitToNextStage(Action onComplete)
		{
			return null;
		}

		private void CheckForComplete()
		{
			if (_shotsFired <= 0 || _runtimeStageRoot == null || _gameplayLocked || _endSequenceStarted)
			{
				return;
			}

			int remaining = CountRemainingObjects(true);
			if (remaining != _lastLoggedRemaining)
			{
				_lastLoggedRemaining = remaining;
				UnityEngine.Debug.Log($"[GameController] Remaining objects on table: {remaining}");
				if (remaining > 0 && remaining <= 5)
				{
					foreach (var o in _spawnedObjects)
					{
						if (o == null || !o.gameObject.activeInHierarchy) continue;
						if (IsObjectCleared(o)) continue;
						var p = GetPhysicsPosition(o);
						float lowest = GetObjectLowestY(o);
						UnityEngine.Debug.Log(
							$"[GameController] still up: {o.name} phys=({p.x:F2},{p.y:F2},{p.z:F2}) lowestY={lowest:F2}");
					}
				}
			}
			if (remaining <= 0)
			{
				if (_pendingWinTime < 0f)
				{
					_pendingWinTime = Time.time + WinSettleDelay;
					UnityEngine.Debug.Log($"[GameController] All objects cleared, win in {WinSettleDelay}s");
				}
			}
			else
			{
				_pendingWinTime = -1f;
			}
		}

		public void CompleteStage()
		{
			WinLevel();
		}

		private void WinLevel()
		{
			if (_gameplayLocked || _endSequenceStarted)
			{
				return;
			}
			_endSequenceStarted = true;
			_gameplayLocked = true;
			_pendingWinTime = -1f;
			UnityEngine.Debug.Log("[GameController] Win");
			SetBallHudVisible(false);
			var popups = ResolvePopupController();
			if (popups != null)
			{
				popups.Open(Popups.PopupType.Win);
			}
			else
			{
				UnityEngine.Debug.LogWarning("[GameController] Win popup missing, return Menu");
				Scene.SceneHandler.LoadScene(Scene.SceneType.Menu);
			}
		}

		private void CheckForFail()
		{
			if (_gameplayLocked || _remainingMoves > 0)
			{
				return;
			}

			if (_outOfMovesTime <= 0f)
			{
				_outOfMovesTime = Time.time;
			}

			// 先判胜利（罐头可能在最后一发后才掉完）
			CheckForComplete();
			if (_gameplayLocked || _pendingWinTime > 0f)
			{
				return;
			}

			_liveBalls.RemoveAll(b => b == null || !b.gameObject.activeInHierarchy);

			// 子弹归零后短延迟即弹结算，无需再点、不等球完全停下
			if ((Time.time - _outOfMovesTime) < OutOfMovesForceFailDelay)
			{
				return;
			}

			if (CountRemainingObjects(true) <= 0)
			{
				if (_pendingWinTime < 0f)
				{
					_pendingWinTime = Time.time;
				}
				return;
			}

			Fail();
		}

		public void Fail()
		{
			if (_gameplayLocked || _endSequenceStarted)
			{
				return;
			}
			_endSequenceStarted = true;
			_gameplayLocked = true;
			_pendingWinTime = -1f;
			UnityEngine.Debug.Log("[GameController] Fail -> Ego");
			SetBallHudVisible(false);
			var popups = ResolvePopupController();
			if (popups != null)
			{
				popups.Open(Popups.PopupType.Ego);
			}
			else
			{
				UnityEngine.Debug.LogError("[GameController] Ego popup missing");
			}
		}

		private static void SetBallHudVisible(bool visible)
		{
			var balls = GameObject.Find("Balls");
			if (balls != null)
			{
				balls.SetActive(visible);
			}
			foreach (var t in UnityEngine.Object.FindObjectsOfType<Transform>(true))
			{
				if (t != null && (t.name == "Balls" || t.name == "BallSign"))
				{
					t.gameObject.SetActive(visible);
				}
			}
		}

		private static Popups.PopupController ResolvePopupController()
		{
			var popups = ServiceLocator.Get<Popups.PopupController>();
			if (popups == null)
			{
				popups = UnityEngine.Object.FindObjectOfType<Popups.PopupController>(true);
			}
			if (popups == null)
			{
				return null;
			}

			// PopupCanvas 默认 inactive，Awake 未跑；打开前强制激活整条父链
			var t = popups.transform;
			while (t != null)
			{
				if (!t.gameObject.activeSelf)
				{
					t.gameObject.SetActive(true);
				}
				t = t.parent;
			}
			return popups;
		}

		public void OnEgoRejected()
		{
			_gameplayLocked = false;
			// 失败后放弃复活、返回主菜单时展示插屏广告（平台自带限频，编辑器下自动跳过）
			AdHelper.ShowInterstitial(InterShowSource.LevelLose, null);
			Scene.SceneHandler.LoadScene(Scene.SceneType.Menu);
		}

		public void IncreaseEndBlocker()
		{
		}

		public void DecreaseEndBlocker()
		{
		}

		public void OnEgoBought(int moves)
		{
			_remainingMoves = Mathf.Max(0, _remainingMoves) + Mathf.Max(1, moves);
			_gameplayLocked = false;
			_endSequenceStarted = false;
			_outOfMovesTime = 0f;
			_pendingWinTime = -1f;
			SetBallHudVisible(true);
			UpdateRemainingMoves();
			UnityEngine.Debug.Log($"[GameController] Ego bought, moves={_remainingMoves}");
		}

		public void OnGameQuit()
		{
		}

		public bool IsFinished()
		{
			return false;
		}

		public bool ShouldSkipMenuAfterWin()
		{
			return false;
		}

		public bool ShouldTryShowInterAfterWin()
		{
			return false;
		}

		public int GetActiveStreakCount()
		{
			return 0;
		}

		public int GetCoinRewardForLevel()
		{
			return 0;
		}

		protected override void OnDestroy()
		{
		}
	}
}
