using System;
using System.ComponentModel;
using Audio;
using Gameplay.Collisions;
using Level;
using SRDebugger;
using UnityEngine;
using Util;

namespace Gameplay.Objects
{
	public abstract class BaseObject : MonoBehaviour, IContactNodeOwner
	{
		[SROption]
		[Category("Test")]
		public static float CanRocketBoomMultiplier;

		public ObjectType objectType;

		public FloatTriplet size;

		public Rigidbody rb;

		public MeshRenderer meshRenderer;

		private Quaternion _lastRotation;

		private Vector3 _lastVelocity;

		protected LevelObjectData ObjectData;

		private bool _dampened;

		protected Collider Collider;

		[NonSerialized]
		public bool BeingDestroyed;

		[NonSerialized]
		public ContactNode ContactNode;

		private const float AngularDrag = 0f;

		private const float Drag = 0f;

		public const float DynamicFriction = 0.6f;

		public const float StaticFriction = 0.6f;

		public const float Bounciness = 0f;

		public Table TouchingTable { get; set; }

		public Vector3 ApplyRocketHitBoomMultiplier(Vector3 impulse)
		{
			return default(Vector3);
		}

		public virtual void Initialize(LevelObjectData objectData)
		{
			ObjectData = objectData;
			if (objectData != null)
			{
				objectType = objectData.type;
				size = objectData.size;
			}
			if (rb == null)
			{
				rb = GetComponent<Rigidbody>();
			}
			if (rb == null)
			{
				rb = GetComponentInChildren<Rigidbody>(true);
			}
			if (Collider == null)
			{
				Collider = GetComponent<Collider>();
			}
			if (Collider == null)
			{
				Collider = GetComponentInChildren<Collider>(true);
			}
			if (meshRenderer == null)
			{
				meshRenderer = GetComponentInChildren<MeshRenderer>(true);
			}
			if (rb != null)
			{
				// 开局先冻结，等关卡就绪后再解冻，避免未支撑时直接掉落
				rb.isKinematic = true;
				rb.useGravity = true;
				rb.velocity = Vector3.zero;
				rb.angularVelocity = Vector3.zero;
				rb.drag = Drag;
				rb.angularDrag = AngularDrag;
				rb.Sleep();
			}
			BeingDestroyed = false;
		}

		public void SetPhysicsActive(bool active)
		{
			if (rb == null)
			{
				rb = GetComponent<Rigidbody>();
			}
			if (rb == null)
			{
				return;
			}
			rb.isKinematic = !active;
			if (active)
			{
				rb.WakeUp();
			}
			else
			{
				rb.velocity = Vector3.zero;
				rb.angularVelocity = Vector3.zero;
				rb.Sleep();
			}
		}

		protected abstract int GetLayer();

		public abstract Audio.AudioType GetHitAudioType();

		protected virtual void Start()
		{
		}

		protected virtual void FixedUpdate()
		{
		}

		private float GetDampeningRatio()
		{
			return 0f;
		}

		public virtual void SetObjectMass()
		{
		}

		public void OnCollision(Collision collision)
		{
		}

		public void OnTrigger(Collider other)
		{
		}

		protected Quaternion GetRbDeltaRotation()
		{
			return default(Quaternion);
		}

		protected Vector3 GetLastVelocity()
		{
			return default(Vector3);
		}

		public bool HasSignificantMovement()
		{
			return false;
		}

		protected abstract void OnGroundHit(Collision collision);

		public abstract BallObjectCollisionResult OnBallHit(BallObjectCollision collision);

		protected void DestroyObject()
		{
		}

		public abstract void DestroyByTnt();

		public abstract void DestroyByRocket();

		public virtual LevelObjectData GetDataForLevel()
		{
			return null;
		}

		public static float GetMass(ObjectType type, float volume)
		{
			return 0f;
		}
	}
}
