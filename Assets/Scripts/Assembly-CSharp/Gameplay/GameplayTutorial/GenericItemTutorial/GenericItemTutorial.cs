using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Level;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.GameplayTutorial.GenericItemTutorial
{
	public class GenericItemTutorial : TutorialBase
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass23_0
		{
			public GenericItemTutorial _003C_003E4__this;

			public bool step1Clicked;

			internal void _003CTutorialRoutine_003Eb__0()
			{
			}

			internal void _003CTutorialRoutine_003Eb__1()
			{
			}

			internal void _003CTutorialRoutine_003Eb__2()
			{
			}

			internal void _003CTutorialRoutine_003Eb__3()
			{
			}

			internal void _003CTutorialRoutine_003Eb__4()
			{
			}

			internal void _003CTutorialRoutine_003Eb__5()
			{
			}

			internal bool _003CTutorialRoutine_003Eb__6()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CTutorialRoutine_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GenericItemTutorial _003C_003E4__this;

			private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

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
			public _003CTutorialRoutine_003Ed__23(int _003C_003E1__state)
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
		private TutorialTint tint;

		[SerializeField]
		private TextMeshProUGUI itemTitle;

		[SerializeField]
		private Image itemIcon;

		[SerializeField]
		private TextMeshProUGUI descriptionText;

		[SerializeField]
		private Transform newItemTitleEffects;

		[SerializeField]
		private AnimationCurve newItemTitleScaleCurve;

		[SerializeField]
		private float newItemTitleScaleTime;

		[SerializeField]
		private Transform titleEffects;

		[SerializeField]
		private AnimationCurve titleScaleCurve;

		[SerializeField]
		private float titleScaleTime;

		[SerializeField]
		private Transform descriptionEffects;

		[SerializeField]
		private AnimationCurve descriptionScaleCurve;

		[SerializeField]
		private float descriptionScaleTime;

		[SerializeField]
		private Transform continueEffects;

		[SerializeField]
		private AnimationCurve continueScaleCurve;

		[SerializeField]
		private float continueScaleTime;

		[SerializeField]
		private AnimationCurve iconScaleCurve;

		[SerializeField]
		private float iconScaleTime;

		[SerializeField]
		private float iconScaleDuration;

		[SerializeField]
		private ParticleSystem[] iconParticles;

		private GenericItemTutorialType _nextTypeToPlay;

		public override void Play(TutorialManager manager, Action<int, int> onStageComplete)
		{
		}

		public override bool ShouldPlay(LevelData levelData)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CTutorialRoutine_003Ed__23))]
		private IEnumerator TutorialRoutine(TutorialManager manager)
		{
			return null;
		}
	}
}
