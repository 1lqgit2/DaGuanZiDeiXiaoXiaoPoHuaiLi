using System;
using ABTesting;
using Gameplay.GameplayTutorial;
using IAP.Persisted;
using Newtonsoft.Json;

namespace LocalSave
{
	[Serializable]
	public class SaveData
	{
		[JsonIgnore]
		private readonly SaveItem<int> _coins;

		[JsonIgnore]
		private readonly SaveItem<int> _prelevelRocket;

		[JsonIgnore]
		private readonly SaveItem<int> _level;

		[JsonIgnore]
		private readonly SaveItem<string> _userId;

		[JsonIgnore]
		private readonly SaveItem<int> _lifeCount;

		[JsonIgnore]
		private readonly SaveItem<int> _lifeTimerStart;

		[JsonIgnore]
		private readonly SaveItem<bool> _musicOn;

		[JsonIgnore]
		private readonly SaveItem<bool> _sfxOn;

		[JsonIgnore]
		private readonly SaveItem<bool> _hapticOn;

		[JsonIgnore]
		private readonly SaveItem<TutorialProgressData> _tutorialProgress;

		[JsonIgnore]
		private readonly SaveItem<int> _sessionId;

		[JsonIgnore]
		private readonly SaveItem<int> _tryCount;

		[JsonIgnore]
		private readonly SaveItem<bool> _hasNoAds;

		[JsonIgnore]
		private readonly SaveItem<int> _installDay;

		[JsonIgnore]
		private readonly SaveItem<int> _lastLoggedDayId;

		[JsonIgnore]
		private readonly SaveItem<int> _pendingSessionId;

		[JsonIgnore]
		private readonly SaveItem<long> _pendingSessionEndUnixSec;

		[JsonIgnore]
		private readonly SaveItem<float> _pendingSessionActiveDurationSec;

		[JsonIgnore]
		private readonly SaveItem<PersistedABEntries> _abEntries;

		[JsonIgnore]
		private readonly SaveItem<PersistedPurchases> _purchases;

		[JsonIgnore]
		private readonly SaveItem<int> _streakCount;

		[JsonIgnore]
		private readonly SaveItem<string> _buildEnvironment;

		[JsonIgnore]
		private readonly SaveItem<string> _campaign;

		[JsonIgnore]
		private readonly SaveItem<string> _country;

		[JsonIgnore]
		private readonly SaveItem<string> _segment;

		[JsonIgnore]
		private readonly SaveItem<int> _rateUsLastShownLevel;

		[JsonIgnore]
		private readonly SaveItem<int> _unlimitedLifeEnd;

		[JsonIgnore]
		private readonly SaveItem<int> _unlimitedLifeTime;

		[JsonIgnore]
		private readonly SaveItem<bool> _seenRewardedEgoOnce;

		[JsonProperty("coins")]
		public int Coins
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("prelevel_rocket")]
		public int PrelevelRocket
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("level")]
		public int Level
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("user_id")]
		public string UserId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[JsonProperty("life_count")]
		public int LifeCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("life_timer_start")]
		public int LifeTimerStart
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("music_on")]
		public bool MusicOn
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[JsonProperty("sfx_on")]
		public bool SfxOn
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[JsonProperty("haptic_on")]
		public bool HapticOn
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[JsonProperty("tutorial_progress")]
		public TutorialProgressData TutorialProgress
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[JsonProperty("session_id")]
		public int SessionId
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("try_count")]
		public int TryCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("has_no_ads")]
		public bool HasNoAds
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[JsonProperty("install_day")]
		public int InstallDay
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("last_logged_day_id")]
		public int LastLoggedDayId
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("pending_session_id")]
		public int PendingSessionId
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("pending_session_end_unix_sec")]
		public long PendingSessionEndUnixSec
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		[JsonProperty("pending_session_active_duration_sec")]
		public float PendingSessionActiveDurationSec
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[JsonProperty("ab_entries")]
		public PersistedABEntries ABEntries
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[JsonProperty("purchases")]
		public PersistedPurchases Purchases
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[JsonProperty("streak_count")]
		public int StreakCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("build_environment")]
		public string BuildEnvironment
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[JsonProperty("campaign")]
		public string Campaign
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[JsonProperty("country")]
		public string Country
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[JsonProperty("segment")]
		public string Segment
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[JsonProperty("rate_us_last_shown_level")]
		public int RateUsLastShownLevel
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("unlimited_life_end")]
		public int UnlimitedLifeEnd
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("unlimited_life_time")]
		public int UnlimitedLifeTime
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[JsonProperty("seen_rewarded_ego_once")]
		public bool SeenRewardedEgoOnce
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
