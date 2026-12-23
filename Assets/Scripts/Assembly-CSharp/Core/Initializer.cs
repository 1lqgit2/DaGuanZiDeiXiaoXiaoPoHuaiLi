using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Service;
using UnityEngine;

namespace Core
{
	public class Initializer : ServiceMonoBehaviour
	{
		public enum ATTStatus
		{
			UnableToRetrieve = -1,
			NotDetermined = 0,
			Restricted = 1,
			Denied = 2,
			Authorized = 3
		}

		[CompilerGenerated]
		private sealed class _003CTryShowAttPopup_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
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
			public _003CTryShowAttPopup_003Ed__2(int _003C_003E1__state)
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

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		public static void Init()
		{
		}

		public void Initialize()
		{
		}

		[IteratorStateMachine(typeof(_003CTryShowAttPopup_003Ed__2))]
		public IEnumerator TryShowAttPopup()
		{
			return null;
		}
	}
}
