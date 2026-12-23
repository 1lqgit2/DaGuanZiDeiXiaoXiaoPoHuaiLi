using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Gameplay.Level
{
	public static class RemoteCollectionUpdater
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass11_0
		{
			public string infoString;

			public Exception error;

			public Task installTask;

			internal void _003CRunDownloadCoroutine_003Eb__0(string result)
			{
			}

			internal void _003CRunDownloadCoroutine_003Eb__1(Exception ex)
			{
			}

			internal bool _003CRunDownloadCoroutine_003Eb__2()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass12_0
		{
			public Task<string> task;

			internal bool _003CGetCollectionInfoCoroutine_003Eb__0()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CEnsureCollectionReadyCoroutine_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float timeoutSeconds;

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
			public _003CEnsureCollectionReadyCoroutine_003Ed__10(int _003C_003E1__state)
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
		private sealed class _003CGetCollectionInfoCoroutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public string collectionName;

			public TimeSpan timeout;

			private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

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
			public _003CGetCollectionInfoCoroutine_003Ed__12(int _003C_003E1__state)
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
		private sealed class _003CRunDownloadCoroutine_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float timeoutSeconds;

			private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

			private string _003CcollectionName_003E5__2;

			private float _003CstartTime_003E5__3;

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
			public _003CRunDownloadCoroutine_003Ed__11(int _003C_003E1__state)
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

		private const string RootFolderName = "collections_v1";

		private const float DefaultTimeoutSeconds = 8f;

		private static bool _isRunning;

		private static bool _rerunRequested;

		public static bool IsFetchComplete { get; private set; }

		public static void RequestCollectionUpdateIfNeeded()
		{
		}

		[IteratorStateMachine(typeof(_003CEnsureCollectionReadyCoroutine_003Ed__10))]
		public static IEnumerator EnsureCollectionReadyCoroutine(float timeoutSeconds = 8f)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CRunDownloadCoroutine_003Ed__11))]
		private static IEnumerator RunDownloadCoroutine(float timeoutSeconds)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetCollectionInfoCoroutine_003Ed__12))]
		private static IEnumerator GetCollectionInfoCoroutine(string collectionName, Action<string> onSuccess, Action<Exception> onError, TimeSpan timeout)
		{
			return null;
		}

		private static string BuildCollectionZipUrl(string collectionName, string zipName)
		{
			return null;
		}

		private static string BuildCollectionInfoUrl(string collectionName)
		{
			return null;
		}
	}
}
