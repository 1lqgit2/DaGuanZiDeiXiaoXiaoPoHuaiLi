using System;
using System.Collections.Generic;
using System.ComponentModel;
using Gameplay.Collisions;
using Gameplay.Objects;
using SRDebugger;
using UnityEngine;
using Util;

namespace Gameplay
{
	public class Ball : MonoBehaviour, IContactNodeOwner
	{
		public Rigidbody rb;

		[SerializeField]
		private MeshRenderer ballRenderer;

		[SerializeField]
		private Collider ballCollider;

		[NonSerialized]
		public BallState State;

		[SROption]
		[Category("Test")]
		public static float BallRadius;

		[SROption]
		[Category("Test")]
		public static float MassMultiplier;

		private Cannon _cannon;

		private Material _material;

		private bool _beingDestroyed;

		private float _destroyTimer;

		private const float BallHitSpeed = 90f;

		private const float FirstHitBoomPower = 3f;

		private static float _ballRelativeVelocityThresholdSqr;

		private bool _slowedAfterFirstHit;

		private RaycastHit[] _hits;

		private readonly List<float> _velocityCutoffsOnBreak;

		private int _velocityCutoffsOnBreakIndex;

		private int _triggerSweepMask;

		private int _colliderSweepMask;

		private int _opacityPropId;

		private int _specularRoughnessPropId;

		private int _metalnessPropId;

		private float _startingOpacity;

		private float _startingSpecularRoughness;

		private float _startingMetalness;

		private bool _changedDrag;

		[NonSerialized]
		public ContactNode ContactNode;

		public Table TouchingTable { get; set; }

		public void Initialize(Cannon cannon)
		{
			_cannon = cannon;
			if (rb == null)
			{
				rb = GetComponent<Rigidbody>();
			}
			if (ballCollider == null)
			{
				ballCollider = GetComponent<Collider>();
			}
			if (rb != null)
			{
				rb.isKinematic = true;
				rb.velocity = Vector3.zero;
				rb.angularVelocity = Vector3.zero;
			}
			State = BallState.Idle;
			_beingDestroyed = false;
		}

		public void Shoot(Vector3 direction, float ballSpeed)
		{
			if (rb == null)
			{
				rb = GetComponent<Rigidbody>();
			}
			if (rb == null)
			{
				rb = gameObject.AddComponent<Rigidbody>();
			}

			rb.isKinematic = false;
			rb.useGravity = true;
			rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			rb.velocity = direction.sqrMagnitude > 0.01f ? direction : transform.forward * Mathf.Max(1f, ballSpeed);
			State = BallState.Shot;
			_destroyTimer = 8f;
			_beingDestroyed = false;
			gameObject.SetActive(true);
		}

		public void Recycle()
		{
			if (rb != null)
			{
				rb.velocity = Vector3.zero;
				rb.angularVelocity = Vector3.zero;
				rb.isKinematic = true;
			}
			State = BallState.Idle;
			_beingDestroyed = false;
		}

		private void PlayScaleAnimation()
		{
		}

		public void SetMass(float mass)
		{
			if (rb == null)
			{
				rb = GetComponent<Rigidbody>();
			}
			if (rb != null)
			{
				rb.mass = Mathf.Max(0.1f, mass);
			}
		}

		private void Update()
		{
			if (State != BallState.Shot || _beingDestroyed)
			{
				return;
			}

			_destroyTimer -= Time.deltaTime;
			if (_destroyTimer <= 0f || transform.position.y < -20f)
			{
				_beingDestroyed = true;
				if (_cannon != null)
				{
					_cannon.OnBallDestroyed(this);
				}
				else
				{
					gameObject.SetActive(false);
				}
			}
		}

		private void CheckForDragChange()
		{
		}

		private void FixedUpdate()
		{
		}

		private void SweepForTriggers()
		{
		}

		private void SweepForColliders()
		{
		}

		private void CheckForDestroy()
		{
		}

		private void DestroyBall()
		{
		}

		private void DestroyBallInstant()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (State != BallState.Shot || collision == null || collision.collider == null)
			{
				return;
			}

			var hitObject = collision.collider.GetComponentInParent<BaseObject>();
			if (hitObject == null || hitObject.BeingDestroyed)
			{
				return;
			}

			// 给罐头冲量，方便打落
			var hitRb = hitObject.rb != null ? hitObject.rb : hitObject.GetComponent<Rigidbody>();
			if (hitRb != null)
			{
				hitRb.isKinematic = false;
				Vector3 impulse = rb != null ? rb.velocity : transform.forward * BallHitSpeed;
				if (impulse.sqrMagnitude < 1f && collision.contactCount > 0)
				{
					impulse = -collision.GetContact(0).normal * BallHitSpeed;
				}
				hitRb.AddForce(impulse.normalized * 12f + Vector3.up * 3.5f, ForceMode.Impulse);
			}
		}

		private void OnHitBlocker(Collision collision)
		{
		}

		private void OnHitObject(Collision collision)
		{
		}

		private void ApplyBoomOnFirstHit(BallObjectCollision collision)
		{
		}

		private void OnHitObjectTrigger(Collider other)
		{
		}

		private void OnHitInternal(BaseObject objectInstance, BallObjectCollision ballObjectCollision, bool isFirstHit)
		{
		}

		private VelocityPair GetCurrentVelocityPair()
		{
			return null;
		}

		private bool ApplyCutoffOnBreak(VelocityPair pair)
		{
			return false;
		}

		private void ApplySlowBeforeFirstHit(VelocityPair pair)
		{
		}

		private void OnHitTabletop(Collision collision)
		{
		}

		private void ApplyVelocityPairToRb(VelocityPair pair)
		{
		}

		private void OnHitGround(Collision collision)
		{
		}

		public bool HasSignificantMovement()
		{
			return false;
		}

		private bool HasSignificantRelativeMovement()
		{
			return false;
		}

		public Vector3 ApplyRocketHitBoomMultiplier(Vector3 impulse)
		{
			return default(Vector3);
		}
	}
}
