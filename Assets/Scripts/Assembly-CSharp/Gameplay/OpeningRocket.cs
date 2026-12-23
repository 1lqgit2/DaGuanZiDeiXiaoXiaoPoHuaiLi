using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using SRDebugger;
using UnityEngine;

namespace Gameplay
{
	public class OpeningRocket : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CFlightRoutine_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public OpeningRocket _003C_003E4__this;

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
			public _003CFlightRoutine_003Ed__65(int _003C_003E1__state)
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
		private sealed class _003CRunQuadraticSegment_003Ed__66 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public OpeningRocket _003C_003E4__this;

			private float _003Cpeak_003E5__2;

			private float _003Celapsed_003E5__3;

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
			public _003CRunQuadraticSegment_003Ed__66(int _003C_003E1__state)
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
		private sealed class _003CRunQuarticSegment_003Ed__68 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public OpeningRocket _003C_003E4__this;

			private float _003Cpeak_003E5__2;

			private float _003Celapsed_003E5__3;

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
			public _003CRunQuarticSegment_003Ed__68(int _003C_003E1__state)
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
		private sealed class _003CRunWaitSegment_003Ed__67 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public OpeningRocket _003C_003E4__this;

			private Vector3 _003CbasePosition_003E5__2;

			private float _003Celapsed_003E5__3;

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
			public _003CRunWaitSegment_003Ed__67(int _003C_003E1__state)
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

		private const float HitProximitySqr = 0.25f;

		private const float FirstHitBoomPower = 3f;

		[SROption]
		public static float WaitAfterQuadraticSeconds;

		private const int ArcLengthLutSegments = 64;

		[SROption]
		public static float peakScale;

		[SROption]
		public static float quadraticLegDuration;

		[SROption]
		public static float quarticLegDuration;

		[SROption]
		public static float quadraticRotateSpeed;

		[SROption]
		public static float waitRotateSpeedStart;

		[SROption]
		public static float waitRotateSpeedEnd;

		[SROption]
		public static float quarticRotateSpeed;

		[SROption]
		public static bool ShouldRocketsSync;

		[SerializeField]
		private GameObject rocketVisual;

		[SerializeField]
		private ParticleSystem[] flyParticles;

		[SerializeField]
		private ParticleSystem[] starParticles;

		[SerializeField]
		private GameObject explodeParticle;

		[SerializeField]
		private MeshRenderer[] rendererParts;

		[SROption]
		public static float waitBobOffset;

		[SROption]
		public static float bobDescentDuration;

		private Func<BaseObject> _targetSelector;

		private BaseObject _targetObject;

		private Vector3 _targetPoint;

		private bool _completed;

		private float _durationQuadratic;

		private float _durationWait;

		private float _durationStraight;

		private Coroutine _flightCoroutine;

		private Quaternion _spinOffset;

		private float _lastQuadraticPathZ;

		private int[] _originalRenderQueues;

		private string[] _originalSortingLayerNames;

		private int[] _originalSortingOrders;

		private int[] _originalFlyParticleRenderQueues;

		private string[] _originalFlyParticleSortingLayerNames;

		private int[] _originalFlyParticleSortingOrders;

		private int[] _originalStarParticleRenderQueues;

		private string[] _originalStarParticleSortingLayerNames;

		private int[] _originalStarParticleSortingOrders;

		private Vector3 _worldPathStart;

		private Vector3 _quadraticControl;

		private Vector3 _quadraticEnd;

		private float _quadraticArcLength;

		private float[] _quadArcU;

		private float[] _quadArcCumulative;

		private Vector3 _quarticSegmentStart;

		private Vector3 _quarticP0;

		private Vector3 _quarticP1;

		private Vector3 _quarticP2;

		private Vector3 _quarticP3;

		private Vector3 _quarticP4;

		private bool _quarticTargetIsRight;

		private float _quarticP2XOffset;

		private float _quarticP3OffsetX;

		private float _quarticP3OffsetY;

		private float _quarticArcLength;

		private float[] _quarticArcU;

		private float[] _quarticArcCumulative;

		private int _rocketIndex;

		private List<int> _rocketIndexesWithAudio;

		public bool IsComplete => false;

		public static Quaternion RotationWithUpAlong(Vector3 travelDirection)
		{
			return default(Quaternion);
		}

		public void BeginFlight(int index, int totalCount, Func<BaseObject> targetSelector)
		{
		}

		private void OnDestroy()
		{
		}

		private void StopFlightIfRunning()
		{
		}

		[IteratorStateMachine(typeof(_003CFlightRoutine_003Ed__65))]
		private IEnumerator FlightRoutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CRunQuadraticSegment_003Ed__66))]
		private IEnumerator RunQuadraticSegment()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CRunWaitSegment_003Ed__67))]
		private IEnumerator RunWaitSegment()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CRunQuarticSegment_003Ed__68))]
		private IEnumerator RunQuarticSegment()
		{
			return null;
		}

		private bool TargetStillValid()
		{
			return false;
		}

		private float SampleQuadraticU(float tNorm)
		{
			return 0f;
		}

		private float SampleQuarticU(float tNorm)
		{
			return 0f;
		}

		private static void BuildQuadraticArcLengthLut(Vector3 p0, Vector3 p1, Vector3 p2, out float totalLength, out float[] uSamples, out float[] cumulative)
		{
			totalLength = default(float);
			uSamples = null;
			cumulative = null;
		}

		private static float ArcLengthToU(float targetS, float[] uSamples, float[] cumulative)
		{
			return 0f;
		}

		private static Vector3 QuadraticBezierPoint(Vector3 p0, Vector3 p1, Vector3 p2, float t)
		{
			return default(Vector3);
		}

		private static Vector3 QuadraticBezierDerivative(Vector3 p0, Vector3 p1, Vector3 p2, float t)
		{
			return default(Vector3);
		}

		private static Vector3 QuarticBezierPoint(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, float t)
		{
			return default(Vector3);
		}

		private static Vector3 QuarticBezierDerivative(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, float t)
		{
			return default(Vector3);
		}

		private static void BuildQuarticArcLengthLut(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, out float totalLength, out float[] uSamples, out float[] cumulative)
		{
			totalLength = default(float);
			uSamples = null;
			cumulative = null;
		}

		private bool ApplyDeferredTarget()
		{
			return false;
		}

		private void UpdateTargetPoint()
		{
		}

		private void CacheQuarticShapeOffsets()
		{
		}

		private void UpdateQuarticControlPoints(Vector3 p0, Vector3 target)
		{
		}

		private void ArriveAndExplode()
		{
		}

		private static void ApplyBoomOnHit(BaseObject hitObject, Vector3 boomOrigin)
		{
		}

		private void Abort()
		{
		}

		private void RestoreOriginalRenderState()
		{
		}

		private void CancelFlightWithoutExplode()
		{
		}
	}
}
