using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Networking;

namespace Geo
{
	public static class GeoClient
	{
		[CompilerGenerated]
		private sealed class _003CGetJson_003Ed__3<TResponse> : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public string url;

			public Action<string> onError;

			public Action<TResponse> onOk;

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
			public _003CGetJson_003Ed__3(int _003C_003E1__state)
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

		private const string GeoServiceBaseUrl = "https://geo-parser-srggdyq22a-uc.a.run.app";

		private const int TimeoutSeconds = 10;

		public static void GetInstallCountry(Action<GetCountryResponseDto> onOk, Action<string> onError)
		{
		}

		[IteratorStateMachine(typeof(_003CGetJson_003Ed__3<>))]
		private static IEnumerator GetJson<TResponse>(string url, Action<TResponse> onOk, Action<string> onError)
		{
			return null;
		}
	}
}
