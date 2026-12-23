using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay
{
	public class Cannon : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CPrewarmBallsRoutine_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Cannon _003C_003E4__this;

			private Ball _003Cball_003E5__2;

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
			public _003CPrewarmBallsRoutine_003Ed__16(int _003C_003E1__state)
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

		private const float BallSpeed = 180f;

		private const float BallMass = 1.5f;

		[SerializeField]
		private UnityEngine.Camera mainCamera;

		[SerializeField]
		private GameObject ballPrefab;

		[SerializeField]
		private Transform rootTransform;

		[SerializeField]
		private Transform spawnTransform;

		[SerializeField]
		private Animator animator;

		[SerializeField]
		private ParticleSystem shootParticle;

		private BoundingPlane _boundingPlane;

		private int _targetLayerMask;

		private Queue<Ball> _ballPool = new Queue<Ball>();

		public void SetPlaneBounds(List<BaseObject> objects, List<Table> tables)
		{
		}

		public void InitializeBallPool(int ballPoolSize)
		{
			if (_ballPool == null)
			{
				_ballPool = new Queue<Ball>();
			}
			_ballPool.Clear();
			if (ballPrefab == null)
			{
				UnityEngine.Debug.LogWarning("[Cannon] ballPrefab missing");
				return;
			}
			int count = Mathf.Max(1, ballPoolSize);
			for (int i = 0; i < count; i++)
			{
				var ball = CreateBall();
				if (ball != null)
				{
					ball.gameObject.SetActive(false);
					_ballPool.Enqueue(ball);
				}
			}
		}

		private Ball GetBallFromPool()
		{
			while (_ballPool != null && _ballPool.Count > 0)
			{
				var ball = _ballPool.Dequeue();
				if (ball != null)
				{
					return ball;
				}
			}
			return CreateBall();
		}

		private Ball CreateBall()
		{
			if (ballPrefab == null)
			{
				return null;
			}
			var go = Instantiate(ballPrefab);
			var ball = go.GetComponent<Ball>();
			if (ball == null)
			{
				ball = go.AddComponent<Ball>();
			}
			ball.Initialize(this);
			return ball;
		}

		public void PrewarmBalls()
		{
		}

		[IteratorStateMachine(typeof(_003CPrewarmBallsRoutine_003Ed__16))]
		private IEnumerator PrewarmBallsRoutine()
		{
			return null;
		}

		public void LookAtTarget()
		{
			if (!TryGetTarget(out Vector3 target))
			{
				return;
			}
			Transform lookRoot = rootTransform != null ? rootTransform : transform;
			Vector3 dir = target - lookRoot.position;
			dir.y = 0f;
			if (dir.sqrMagnitude > 0.001f)
			{
				lookRoot.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
			}
		}

		public bool TryShoot(out Ball ball)
		{
			ball = null;
			LookAtTarget();
			if (!TryGetTarget(out Vector3 target))
			{
				return false;
			}

			ball = GetBallFromPool();
			if (ball == null)
			{
				return false;
			}

			Transform spawn = spawnTransform != null ? spawnTransform : transform;
			ball.gameObject.SetActive(true);
			ball.transform.position = spawn.position;
			ball.transform.rotation = spawn.rotation;

			Vector3 toTarget = target - spawn.position;
			Vector3 velocity;
			if (!TryCalculateBallisticVelocity(spawn.position, target, BallSpeed, out velocity))
			{
				velocity = toTarget.normalized * BallSpeed;
			}

			ball.SetMass(BallMass);
			ball.Shoot(velocity, BallSpeed);

			if (shootParticle != null)
			{
				shootParticle.Play();
			}
			if (animator != null)
			{
				animator.SetTrigger("Shoot");
			}
			return true;
		}

		public void OnBallDestroyed(Ball ball)
		{
			if (ball == null)
			{
				return;
			}
			ball.Recycle();
			ball.gameObject.SetActive(false);
			_ballPool.Enqueue(ball);
		}

		private bool TryGetTarget(out Vector3 target)
		{
			target = default;
			var cam = mainCamera != null ? mainCamera : UnityEngine.Camera.main;
			if (cam == null)
			{
				return false;
			}

			Vector3 screenPos = Input.mousePosition;
			if (Input.touchCount > 0)
			{
				screenPos = Input.GetTouch(0).position;
			}

			Ray ray = cam.ScreenPointToRay(screenPos);
			if (TryRayCastToObject(ray, out target))
			{
				return true;
			}
			return TryRayCastToPlane(ray, out target);
		}

		private bool TryRayCastToObject(Ray ray, out Vector3 hitPoint)
		{
			hitPoint = default;
			if (Physics.Raycast(ray, out RaycastHit hit, 500f))
			{
				hitPoint = hit.point;
				return true;
			}
			return false;
		}

		private bool TryRayCastToPlane(Ray ray, out Vector3 hitPoint)
		{
			hitPoint = default;
			var plane = new Plane(Vector3.up, Vector3.zero);
			if (plane.Raycast(ray, out float enter))
			{
				hitPoint = ray.GetPoint(enter);
				return true;
			}
			return false;
		}

		private bool TryCalculateBallisticVelocity(Vector3 a, Vector3 b, float initialSpeed, out Vector3 direction, bool highArc = false)
		{
			direction = default;
			Vector3 delta = b - a;
			float speed = Mathf.Max(1f, initialSpeed);
			// 简化：直射 + 轻微上抬，避免复杂弹道解失败导致无法开火
			direction = delta.normalized * speed;
			direction.y += Mathf.Clamp(delta.magnitude * 0.15f, 2f, 40f);
			return direction.sqrMagnitude > 0.01f;
		}
	}
}
