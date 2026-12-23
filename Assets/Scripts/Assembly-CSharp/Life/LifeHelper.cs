using Service;
using UnityEngine;

namespace Life
{
	/// <summary>
	/// 体力：上限 10，未满时每 30 分钟恢复 1 点。
	/// 用 Unix 时间戳存档，杀进程/离线后再次进入会按真实流逝时间补算。
	/// </summary>
	public class LifeHelper : ServiceMonoBehaviour
	{
		public const int LifeGainInterval = 1800; // 30 分钟
		public const int MaxLifeCount = 10;

		private const string PrefLives = "Lives";
		private const string PrefTimerStart = "LifeTimerStart";
		private const string PrefUnlimited = "UnlimitedLives";
		private const string PrefInited = "LivesInitialized";

		private float _checkAccum;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		public static void Init()
		{
			EnsureDefaults();
			// 最早时机就做离线结算（不依赖场景里是否已有组件）
			ApplyOfflineRegen();
			EnsureRunner();
		}

		private static void EnsureDefaults()
		{
			PlayerPrefs.SetInt(PrefUnlimited, 0);

			if (PlayerPrefs.GetInt(PrefInited, 0) == 0 || !PlayerPrefs.HasKey(PrefLives))
			{
				PlayerPrefs.SetInt(PrefLives, MaxLifeCount);
				PlayerPrefs.SetInt(PrefInited, 1);
				PlayerPrefs.DeleteKey(PrefTimerStart);
			}

			int lives = PlayerPrefs.GetInt(PrefLives, MaxLifeCount);
			if (lives > MaxLifeCount)
			{
				PlayerPrefs.SetInt(PrefLives, MaxLifeCount);
			}

			PlayerPrefs.Save();
		}

		private static void EnsureRunner()
		{
			if (Object.FindObjectOfType<LifeHelper>() != null)
			{
				return;
			}

			var go = new GameObject("LifeHelper");
			Object.DontDestroyOnLoad(go);
			go.AddComponent<LifeHelper>();
		}

		public static LifeHelper Instance
		{
			get
			{
				EnsureRunner();
				return ServiceLocator.Get<LifeHelper>() ?? Object.FindObjectOfType<LifeHelper>();
			}
		}

		protected override void Awake()
		{
			ServiceLocator.Register(this);
			EnsureDefaults();
			ApplyOfflineRegen();
			TriggerTrackers();
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
			{
				PlayerPrefs.Save();
			}
			else
			{
				// 从后台回到前台：立刻按墙上时钟补算离线恢复
				ApplyOfflineRegen();
				TriggerTrackers();
			}
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus)
			{
				PlayerPrefs.Save();
				return;
			}

			ApplyOfflineRegen();
			TriggerTrackers();
		}

		private void Update()
		{
			_checkAccum += Time.unscaledDeltaTime;
			if (_checkAccum < 0.5f)
			{
				return;
			}

			_checkAccum = 0f;
			Check();
		}

		public void Check()
		{
			ApplyOfflineRegen();
			TriggerTrackers();
		}

		/// <summary>
		/// 核心：用存档的 LifeTimerStart 与当前 UTC 时间差，补算离线/在线恢复。
		/// </summary>
		public static void ApplyOfflineRegen()
		{
			if (HasUnlimitedLife())
			{
				return;
			}

			int lives = Mathf.Clamp(PlayerPrefs.GetInt(PrefLives, MaxLifeCount), 0, MaxLifeCount);
			if (lives >= MaxLifeCount)
			{
				if (PlayerPrefs.HasKey(PrefTimerStart))
				{
					PlayerPrefs.DeleteKey(PrefTimerStart);
					PlayerPrefs.Save();
				}
				return;
			}

			int now = NowUnix();
			int start = PlayerPrefs.GetInt(PrefTimerStart, 0);

			// 没有计时起点：从「现在」开始计下一格（无法伪造过去，但之后离线会生效）
			if (start <= 0 || start > now)
			{
				PlayerPrefs.SetInt(PrefLives, lives);
				PlayerPrefs.SetInt(PrefTimerStart, now);
				PlayerPrefs.Save();
				return;
			}

			int elapsed = now - start;
			if (elapsed < LifeGainInterval)
			{
				return;
			}

			int gained = elapsed / LifeGainInterval;
			int newLives = Mathf.Min(MaxLifeCount, lives + gained);
			PlayerPrefs.SetInt(PrefLives, newLives);

			if (newLives >= MaxLifeCount)
			{
				PlayerPrefs.DeleteKey(PrefTimerStart);
			}
			else
			{
				// 保留未满一个周期的余量，离线跨多个 30 分钟也不会丢进度
				int remainder = elapsed % LifeGainInterval;
				PlayerPrefs.SetInt(PrefTimerStart, now - remainder);
			}

			PlayerPrefs.Save();
			Debug.Log($"[LifeHelper] Offline regen +{newLives - lives} (elapsed={elapsed}s) -> {newLives}/{MaxLifeCount}");
		}

		public void LoseLife()
		{
			ApplyOfflineRegen();
			if (HasUnlimitedLife())
			{
				TriggerTrackers();
				return;
			}

			int lives = GetCurrentLifeCount();
			if (lives <= 0)
			{
				TriggerTrackers();
				return;
			}

			lives--;
			PlayerPrefs.SetInt(PrefLives, lives);

			// 从满变未满：开启恢复计时；已在恢复中则保留原起点（离线继续累加）
			if (lives < MaxLifeCount && PlayerPrefs.GetInt(PrefTimerStart, 0) <= 0)
			{
				PlayerPrefs.SetInt(PrefTimerStart, NowUnix());
			}

			PlayerPrefs.Save();
			TriggerTrackers();
		}

		public void AddLife(int count)
		{
			if (count <= 0)
			{
				return;
			}

			ApplyOfflineRegen();
			int lives = Mathf.Min(MaxLifeCount, GetCurrentLifeCount() + count);
			PlayerPrefs.SetInt(PrefLives, lives);
			if (lives >= MaxLifeCount)
			{
				PlayerPrefs.DeleteKey(PrefTimerStart);
			}
			else if (PlayerPrefs.GetInt(PrefTimerStart, 0) <= 0)
			{
				PlayerPrefs.SetInt(PrefTimerStart, NowUnix());
			}

			PlayerPrefs.Save();
			TriggerTrackers();
		}

		public int GetCurrentLifeCount()
		{
			return Mathf.Clamp(PlayerPrefs.GetInt(PrefLives, MaxLifeCount), 0, MaxLifeCount);
		}

		public bool HasLife()
		{
			ApplyOfflineRegen();
			return HasUnlimitedLife() || GetCurrentLifeCount() > 0;
		}

		public void FullLife()
		{
			PlayerPrefs.SetInt(PrefLives, MaxLifeCount);
			PlayerPrefs.DeleteKey(PrefTimerStart);
			PlayerPrefs.Save();
			TriggerTrackers();
		}

		public void SetCurrentLifeCount(int val)
		{
			val = Mathf.Clamp(val, 0, MaxLifeCount);
			PlayerPrefs.SetInt(PrefLives, val);
			if (val >= MaxLifeCount)
			{
				PlayerPrefs.DeleteKey(PrefTimerStart);
			}
			else if (PlayerPrefs.GetInt(PrefTimerStart, 0) <= 0)
			{
				PlayerPrefs.SetInt(PrefTimerStart, NowUnix());
			}

			PlayerPrefs.Save();
			TriggerTrackers();
		}

		public int GetLifeTimerStart()
		{
			return PlayerPrefs.GetInt(PrefTimerStart, 0);
		}

		public void StartLifeTimer()
		{
			PlayerPrefs.SetInt(PrefTimerStart, NowUnix());
			PlayerPrefs.Save();
		}

		public int GetSecondsUntilNextLife()
		{
			ApplyOfflineRegen();

			if (HasUnlimitedLife() || GetCurrentLifeCount() >= MaxLifeCount)
			{
				return 0;
			}

			int start = PlayerPrefs.GetInt(PrefTimerStart, 0);
			int now = NowUnix();
			if (start <= 0 || start > now)
			{
				return LifeGainInterval;
			}

			int elapsed = now - start;
			return Mathf.Max(0, LifeGainInterval - elapsed);
		}

		public static bool HasUnlimitedLife()
		{
			return PlayerPrefs.GetInt(PrefUnlimited, 0) == 1;
		}

		public static string FormatTimer(int totalSeconds)
		{
			totalSeconds = Mathf.Max(0, totalSeconds);
			int h = totalSeconds / 3600;
			int m = (totalSeconds % 3600) / 60;
			int s = totalSeconds % 60;
			if (h > 0)
			{
				return $"{h:00}:{m:00}:{s:00}";
			}

			return $"{m:00}:{s:00}";
		}

		private static int NowUnix()
		{
			return (int)System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		}

		private void TriggerTrackers()
		{
			LifeTrackerHelper.TriggerLifeCountTrackers();
			LifeTrackerHelper.TriggerLifeTimerTrackers();
		}
	}
}
