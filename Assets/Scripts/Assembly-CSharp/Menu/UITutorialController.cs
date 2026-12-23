using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Service;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Menu
{
	public class UITutorialController : ServiceMonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass7_0
		{
			public bool clicked;

			internal void _003CPrelevelStreakTutorialRoutine_003Eb__0()
			{
			}

			internal bool _003CPrelevelStreakTutorialRoutine_003Eb__1()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass9_0
		{
			public bool clicked;

			internal void _003CPrelevelBoosterRocketTutorialRoutine_003Eb__0()
			{
			}

			internal bool _003CPrelevelBoosterRocketTutorialRoutine_003Eb__1()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CPrelevelBoosterRocketTutorialRoutine_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RectTransform transformToHighlight;

			public UITutorialController _003C_003E4__this;

			private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

			public FlowButton button;

			private Transform _003ColdParent_003E5__2;

			private int _003ColdSiblingIndex_003E5__3;

			private Color _003CtintColor_003E5__4;

			private TweenerCore<Vector2, Vector2, VectorOptions> _003CarrowMoveTween_003E5__5;

			private UnityAction _003ConClickAction_003E5__6;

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
			public _003CPrelevelBoosterRocketTutorialRoutine_003Ed__9(int _003C_003E1__state)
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
		private sealed class _003CPrelevelStreakTutorialRoutine_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RectTransform transformToHighlight;

			public UITutorialController _003C_003E4__this;

			private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

			public Action onClick;

			private Transform _003ColdParent_003E5__2;

			private int _003ColdSiblingIndex_003E5__3;

			private Color _003CtintColor_003E5__4;

			private TweenerCore<Vector2, Vector2, VectorOptions> _003CarrowMoveTween_003E5__5;

			private FlowButton _003Cbutton_003E5__6;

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
			public _003CPrelevelStreakTutorialRoutine_003Ed__7(int _003C_003E1__state)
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
		private GameObject tutorialCanvas;

		[SerializeField]
		private Image tutorialTint;

		[SerializeField]
		private FlowButton tintButton;

		[SerializeField]
		private RectTransform highlightParent;

		[SerializeField]
		private RectTransform arrowTransform;

		[SerializeField]
		private RectTransform prelevelBoosterTextPanel;

		public void PlayPrelevelStreakTutorial(RectTransform transformToHighlight, Action onClick)
		{
		}

		[IteratorStateMachine(typeof(_003CPrelevelStreakTutorialRoutine_003Ed__7))]
		private IEnumerator PrelevelStreakTutorialRoutine(RectTransform transformToHighlight, Action onClick)
		{
			return null;
		}

		public void PlayPrelevelBoosterRocketTutorial(RectTransform transformToHighlight, FlowButton button)
		{
		}

		[IteratorStateMachine(typeof(_003CPrelevelBoosterRocketTutorialRoutine_003Ed__9))]
		private IEnumerator PrelevelBoosterRocketTutorialRoutine(RectTransform transformToHighlight, FlowButton button)
		{
			return null;
		}
	}
}
