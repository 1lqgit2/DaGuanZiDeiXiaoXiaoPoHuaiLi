using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace LocalSave
{
	public class SaveHelper : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAutoSaveRoutine_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float interval;

			private WaitForSecondsRealtime _003CintervalTime_003E5__2;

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
			public _003CAutoSaveRoutine_003Ed__3(int _003C_003E1__state)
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

		public void OnApplicationPause(bool pause)
		{
		}

		public void OnApplicationQuit()
		{
		}

		public void StartAutoSave(float interval)
		{
		}

		[IteratorStateMachine(typeof(_003CAutoSaveRoutine_003Ed__3))]
		private IEnumerator AutoSaveRoutine(float interval)
		{
			return null;
		}
	}
}
