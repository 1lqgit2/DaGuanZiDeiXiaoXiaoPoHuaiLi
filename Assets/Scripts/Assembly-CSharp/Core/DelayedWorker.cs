using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Core
{
	public class DelayedWorker : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CCallAfterRoutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public Action action;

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
			public _003CCallAfterRoutine_003Ed__12(int _003C_003E1__state)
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
		private sealed class _003CCallAtFrameEndRoutine_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Action action;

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
			public _003CCallAtFrameEndRoutine_003Ed__13(int _003C_003E1__state)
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

		private static DelayedWorker _appInstance;

		private static DelayedWorker _sceneInstance;

		private static DelayedWorker AppInstance => null;

		private static DelayedWorker SceneInstance => null;

		public static Coroutine CallAfter(float delay, Action action, LifeType type = LifeType.Scene)
		{
			return null;
		}

		private Coroutine CallAfterOnInstance(float delay, Action action)
		{
			return null;
		}

		public static Coroutine CallAtFrameEnd(Action action)
		{
			return null;
		}

		private Coroutine CallAtFrameEndOnInstance(Action action)
		{
			return null;
		}

		public static void Kill(Coroutine routine)
		{
		}

		private void KillOnInstance(Coroutine routine)
		{
		}

		[IteratorStateMachine(typeof(_003CCallAfterRoutine_003Ed__12))]
		private IEnumerator CallAfterRoutine(float delay, Action action)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CCallAtFrameEndRoutine_003Ed__13))]
		private IEnumerator CallAtFrameEndRoutine(Action action)
		{
			return null;
		}
	}
}
