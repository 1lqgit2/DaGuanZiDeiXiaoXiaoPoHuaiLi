using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using Service;

namespace Gameplay.Collisions
{
	public class PhysicsWarmup : ServiceMonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass1_0
		{
			public PhysicsPerformanceSettings settings;

			internal void _003CWarmupRoutine_003Eb__0(BaseObject x)
			{
			}

			internal void _003CWarmupRoutine_003Eb__1(BaseObject x)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CWarmupRoutine_003Ed__1 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public List<BaseObject> objects;

			private _003C_003Ec__DisplayClass1_0 _003C_003E8__1;

			private int _003Csteps_003E5__2;

			private int _003Ci_003E5__3;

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
			public _003CWarmupRoutine_003Ed__1(int _003C_003E1__state)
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

		public void RunWarmup(List<BaseObject> objects)
		{
		}

		[IteratorStateMachine(typeof(_003CWarmupRoutine_003Ed__1))]
		private IEnumerator WarmupRoutine(List<BaseObject> objects)
		{
			return null;
		}
	}
}
