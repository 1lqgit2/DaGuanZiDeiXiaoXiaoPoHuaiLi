using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio;
using Gameplay.Collisions;
using UnityEngine;

namespace Gameplay.Objects
{
	public class WormholeObject : BaseObject
	{
		private enum HitType
		{
			Edge = 0,
			Face = 1
		}

		[CompilerGenerated]
		private sealed class _003CHitDestroyRoutine_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WormholeObject _003C_003E4__this;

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
			public _003CHitDestroyRoutine_003Ed__15(int _003C_003E1__state)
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

		private const float WormHoleDestroyWait = 0.05f;

		private const float EdgeThreshold = 0.7f;

		[SerializeField]
		private BoxCollider boxCollider;

		[SerializeField]
		private List<GameObject> insideParts;

		private Vector3 _angularVelocityBeforeHit;

		protected override int GetLayer()
		{
			return 0;
		}

		public override Audio.AudioType GetHitAudioType()
		{
			return default(Audio.AudioType);
		}

		protected override void FixedUpdate()
		{
		}

		protected override void OnGroundHit(Collision collision)
		{
		}

		private void PlayBreakAudio()
		{
		}

		public override BallObjectCollisionResult OnBallHit(BallObjectCollision collision)
		{
			return default(BallObjectCollisionResult);
		}

		public override void DestroyByTnt()
		{
		}

		public override void DestroyByRocket()
		{
		}

		private HitType CalculateHitType(Vector3 contactPoint)
		{
			return default(HitType);
		}

		private void OnFaceHit()
		{
		}

		[IteratorStateMachine(typeof(_003CHitDestroyRoutine_003Ed__15))]
		private IEnumerator HitDestroyRoutine()
		{
			return null;
		}
	}
}
