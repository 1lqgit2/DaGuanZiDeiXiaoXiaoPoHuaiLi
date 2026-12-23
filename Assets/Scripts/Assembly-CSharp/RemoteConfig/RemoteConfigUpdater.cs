using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace RemoteConfig
{
	public static class RemoteConfigUpdater
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass7_0
		{
			public Exception error;

			public string infoString;

			public Task<string> downloadTask;

			internal void _003CFetchCoroutine_003Eb__0(Exception ex)
			{
			}

			internal void _003CFetchCoroutine_003Eb__1(string result)
			{
			}

			internal bool _003CFetchCoroutine_003Eb__2()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass9_0
		{
			public Task<string> task;

			internal bool _003CGetInfoCoroutine_003Eb__0()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CFetchCoroutine_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float timeoutSeconds;

			private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

			private float _003CstartTime_003E5__2;

			private RemoteConfigInfo _003Cinfo_003E5__3;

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
			public _003CFetchCoroutine_003Ed__7(int _003C_003E1__state)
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
		private sealed class _003CGetInfoCoroutine_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan timeout;

			private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

			public Action<string> onSuccess;

			public Action<Exception> onError;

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
			public _003CGetInfoCoroutine_003Ed__9(int _003C_003E1__state)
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

		private const string Bucket = "cannon-fest-prod.firebasestorage.app";

		private const string RootFolderName = "config_v1";

		private const float DefaultTimeoutSeconds = 5f;

		public static bool IsFetchComplete { get; private set; }

		[IteratorStateMachine(typeof(_003CFetchCoroutine_003Ed__7))]
		public static IEnumerator FetchCoroutine(float timeoutSeconds = 5f)
		{
			return null;
		}

		private static bool IsTimeout(Exception ex)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CGetInfoCoroutine_003Ed__9))]
		private static IEnumerator GetInfoCoroutine(Action<Exception> onError, Action<string> onSuccess, TimeSpan timeout)
		{
			return null;
		}

		private static string BuildInfoUrl()
		{
			return null;
		}

		private static string BuildConfigUrl(string configFileName)
		{
			return null;
		}
	}
}
