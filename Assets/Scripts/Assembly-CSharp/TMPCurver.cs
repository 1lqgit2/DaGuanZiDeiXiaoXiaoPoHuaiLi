using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
[ExecuteAlways]
public class TMPCurver : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CApplyNextFrame_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TMPCurver _003C_003E4__this;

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
		public _003CApplyNextFrame_003Ed__10(int _003C_003E1__state)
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

	public AnimationCurve curve;

	public float curveStrength;

	public float slopeSample;

	private TMP_Text _text;

	private bool _isApplying;

	private bool _applyQueued;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnTextChanged(UnityEngine.Object changedObject)
	{
	}

	private void QueueApply()
	{
	}

	[IteratorStateMachine(typeof(_003CApplyNextFrame_003Ed__10))]
	private IEnumerator ApplyNextFrame()
	{
		return null;
	}

	private void ApplyQueued()
	{
	}

	private void ApplyWarp()
	{
	}
}
