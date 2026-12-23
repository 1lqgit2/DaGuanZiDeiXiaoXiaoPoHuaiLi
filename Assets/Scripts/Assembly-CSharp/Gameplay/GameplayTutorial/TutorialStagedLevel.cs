using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Level;
using UnityEngine;

namespace Gameplay.GameplayTutorial
{
	public class TutorialStagedLevel : TutorialBase
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass5_0
		{
			public bool step1Clicked;

			public bool step2Clicked;

			internal void _003CTutorialRoutine_003Eb__0()
			{
			}

			internal bool _003CTutorialRoutine_003Eb__1()
			{
				return false;
			}

			internal void _003CTutorialRoutine_003Eb__2()
			{
			}

			internal bool _003CTutorialRoutine_003Eb__3()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CTutorialRoutine_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialStagedLevel _003C_003E4__this;

			private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

			public Action<int, int> onStageComplete;

			public TutorialManager manager;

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
			public _003CTutorialRoutine_003Ed__5(int _003C_003E1__state)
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

		[SerializeField]
		private GameObject savePanel;

		[SerializeField]
		private GameObject checkPanel;

		[SerializeField]
		private TutorialTint tint;

		public override void Play(TutorialManager manager, Action<int, int> onStageComplete)
		{
		}

		public override bool ShouldPlay(LevelData levelData)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CTutorialRoutine_003Ed__5))]
		private IEnumerator TutorialRoutine(TutorialManager manager, Action<int, int> onStageComplete)
		{
			return null;
		}
	}
}
