using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Networking;

namespace Backend
{
	public static class ApiClient
	{
		[CompilerGenerated]
		private sealed class _003CPostJson_003Ed__7<TRequest, TResponse> : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TRequest request;

			public string url;

			public Action<TResponse> onOk;

			public Action<string> onError;

			private UnityWebRequest _003Cuwr_003E5__2;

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
			public _003CPostJson_003Ed__7(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const string BaseUrl = "https://us-central1-cannon-fest.cloudfunctions.net";

		private const int TimeoutSeconds = 10;

		public static void UserLogin(string userId, int level, Action<UserLoginResponseDto> onOk, Action<string> onError)
		{
		}

		public static void UpsertScore(string userId, int level, Action<UpsertScoreResponseDto> onOk, Action<string> onError)
		{
		}

		public static void GetTopScores(int n, Action<GetTopScoresResponseDto> onOk, Action<string> onError)
		{
		}

		public static void GetTopScoresByCountry(string countryCode, int n, Action<GetTopScoresResponseDto> onOk, Action<string> onError)
		{
		}

		private static void Run(IEnumerator routine)
		{
		}

		[IteratorStateMachine(typeof(_003CPostJson_003Ed__7<, >))]
		private static IEnumerator PostJson<TRequest, TResponse>(string url, TRequest request, Action<TResponse> onOk, Action<string> onError)
		{
			return null;
		}

		private static void HandleResponse<TResponse>(UnityWebRequest uwr, Action<TResponse> onOk, Action<string> onError)
		{
		}

		private static string BuildError(UnityWebRequest uwr, string body)
		{
			return null;
		}
	}
}
