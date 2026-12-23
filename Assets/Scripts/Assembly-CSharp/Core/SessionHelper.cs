using System;
using System.Runtime.CompilerServices;
using Service;

namespace Core
{
	public class SessionHelper : ServiceMonoBehaviour
	{
		private const long SessionTimeoutSec = 300L;

		private static SessionHelper _instance;

		private bool _paused;

		private bool _isActiveTimeCounting;

		private float _activeDurationSec;

		private long _lastFocusOutUnixSec;

		private int _currentDayId;

		public static event Action OnPause
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action OnResume
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static void Initialize()
		{
		}

		private void OnAppOpen()
		{
		}

		private void StartNewSessionWithPendingFlush()
		{
		}

		private void StartNewSession()
		{
		}

		private void CheckForRetention()
		{
		}

		public int GetDayId()
		{
			return 0;
		}

		private void Update()
		{
		}

		private static long GetCurrentUnixSec()
		{
			return 0L;
		}

		private void EnterBackground()
		{
		}

		private void ReturnFromBackground()
		{
		}

		private void SavePendingSessionEndSnapshot(long sessionEndUnixSec)
		{
		}

		private void ClearPendingSessionEnd()
		{
		}

		private void ClearPendingSessionEndIfCurrentSession()
		{
		}

		private void FlushPendingSessionEndIfAny()
		{
		}

		public static int GetSessionId()
		{
			return 0;
		}

		private void SendFirstSessionEvent()
		{
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}

		private void OnApplicationPause(bool pauseStatus)
		{
		}
	}
}
