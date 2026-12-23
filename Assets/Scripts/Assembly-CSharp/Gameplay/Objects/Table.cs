using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Collisions;
using Level;
using UnityEngine;
using Util;

namespace Gameplay.Objects
{
	public class Table : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CMovementRoutine_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Table _003C_003E4__this;

			private WaitForFixedUpdate _003CwaitNextFixedUpdate_003E5__2;

			private Vector3 _003CbasePos_003E5__3;

			private Vector3 _003CposOffset_003E5__4;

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
			public _003CMovementRoutine_003Ed__42(int _003C_003E1__state)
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

		private const float WheelPerimeter = 2.6703537f;

		public MeshRenderer[] meshRenderers;

		[SerializeField]
		private Transform[] partTransforms;

		[SerializeField]
		private BoxCollider boxCollider;

		[SerializeField]
		private Rigidbody rb;

		[SerializeField]
		private Transform tableBottomNormal;

		[SerializeField]
		private Transform tableBottomWheels;

		[SerializeField]
		private Transform tableTopBottomMarker;

		[SerializeField]
		private Transform tableBottomNormalMarker;

		[SerializeField]
		private Transform poleNormalTransform;

		[SerializeField]
		private List<GameObject> ropeAlternatives;

		[SerializeField]
		private List<Transform> wheelTransforms;

		[SerializeField]
		private float width;

		[SerializeField]
		private float depth;

		[SerializeField]
		private float zOffset;

		[SerializeField]
		private bool doesRotate;

		[SerializeField]
		private float rotationSpeed;

		[SerializeField]
		private bool movesHorizontal;

		[SerializeField]
		private float moveHorizontalMin;

		[SerializeField]
		private float moveHorizontalMax;

		[SerializeField]
		private HorizontalDirection initialHorizontalDirection;

		[SerializeField]
		private float horizontalMoveSpeed;

		[SerializeField]
		public bool movesVertical;

		[SerializeField]
		public float moveVerticalMin;

		[SerializeField]
		public float moveVerticalMax;

		[SerializeField]
		private VerticalDirection initialVerticalDirection;

		[SerializeField]
		private float verticalMoveSpeed;

		private float _currentRotationSpeed;

		private float _currentHorizontalVelocity;

		private float _currentVerticalVelocity;

		[NonSerialized]
		public int Id;

		[NonSerialized]
		public ContactNode ContactNode;

		private readonly HashSet<ContactNode> _cluster;

		private readonly Queue<ContactNode> _queue;

		private float timer;

		private bool DoesMove()
		{
			return doesRotate || movesHorizontal || movesVertical;
		}

		public void SetDimensions(float w, float d, float zOff)
		{
			width = Mathf.Max(0.1f, w);
			depth = Mathf.Max(0.1f, d);
			zOffset = zOff;
			Resize();
			UpdateBottomVisuals();
		}

		private void Start()
		{
			Resize();
			UpdateBottomVisuals();
			PickRopeAlternative();
		}

		private void OnValidate()
		{
			if (!Application.isPlaying)
			{
				Resize();
			}
		}

		private void ChangeHorizontalVelocity(float newVelocity)
		{
		}

		private void ChangeVerticalVelocity(float newVelocity)
		{
		}

		private void ApplyImpulseToTouchingOwners(Vector3 axis, float impulse)
		{
		}

		[IteratorStateMachine(typeof(_003CMovementRoutine_003Ed__42))]
		private IEnumerator MovementRoutine()
		{
			return null;
		}

		public HashSet<ContactNode> GetContactCluster()
		{
			return null;
		}

		public void UpdateContactGraph()
		{
		}

		private void Update()
		{
		}

		private void FixedUpdate()
		{
		}

		public Vector3 GetCurrentMovementVector()
		{
			return default(Vector3);
		}

		public Vector3 GetTangentialVelocity(Vector3 objectPosition)
		{
			return default(Vector3);
		}

		public Vector3 GetCurrentRotationVector()
		{
			return default(Vector3);
		}

		public void Resize()
		{
			float w = Mathf.Max(0.1f, width);
			float d = Mathf.Max(0.1f, depth);
			float halfW = w * 0.5f;
			float halfD = d * 0.5f;
			const float partY = 0.675f;

			if (boxCollider == null)
			{
				boxCollider = GetComponent<BoxCollider>();
			}
			if (boxCollider != null)
			{
				var size = boxCollider.size;
				size.x = w;
				size.z = d;
				boxCollider.size = size;
				var center = boxCollider.center;
				center.z = zOffset;
				boxCollider.center = center;
			}

			// partTransforms 顺序与 prefab 一致：
			// 0 Top, 1 Front, 2 Back, 3 Left, 4 Right, 5 FrontLeft, 6 FrontRight, 7 BackLeft, 8 BackRight
			if (partTransforms != null && partTransforms.Length >= 9)
			{
				SetPart(partTransforms[0], 0f, zOffset, w, partY, d);                 // Top
				SetPart(partTransforms[1], 0f, zOffset - halfD, w, partY, 1f);       // Front
				SetPart(partTransforms[2], 0f, zOffset + halfD, w, partY, 1f);       // Back
				SetPart(partTransforms[3], -halfW, zOffset, 1f, partY, d);           // Left
				SetPart(partTransforms[4], halfW, zOffset, 1f, partY, d);            // Right
				SetPart(partTransforms[5], -halfW, zOffset - halfD, 1f, partY, 1f);  // FrontLeft
				SetPart(partTransforms[6], halfW, zOffset - halfD, 1f, partY, 1f);   // FrontRight
				SetPart(partTransforms[7], -halfW, zOffset + halfD, 1f, partY, 1f);  // BackLeft
				SetPart(partTransforms[8], halfW, zOffset + halfD, 1f, partY, 1f);   // BackRight
			}

			// 底座（救生圈/轮子）对准台面中心
			if (tableBottomNormal != null)
			{
				var p = tableBottomNormal.localPosition;
				p.x = 0f;
				p.z = zOffset;
				tableBottomNormal.localPosition = p;
			}
			if (tableBottomWheels != null)
			{
				var p = tableBottomWheels.localPosition;
				p.x = 0f;
				p.z = zOffset;
				tableBottomWheels.localPosition = p;
			}
			if (tableTopBottomMarker != null)
			{
				var p = tableTopBottomMarker.localPosition;
				p.z = zOffset;
				tableTopBottomMarker.localPosition = p;
			}
		}

		private static void SetPart(Transform t, float x, float z, float sx, float sy, float sz)
		{
			if (t == null)
			{
				return;
			}

			t.localPosition = new Vector3(x, 0f, z);
			t.localScale = new Vector3(sx, sy, sz);
		}

		public void AutoFit()
		{
			Resize();
			UpdateBottomVisuals();
		}

		public void SetId(int id)
		{
			Id = id;
		}

		public LevelTableData GetDataForLevel()
		{
			return null;
		}

		public void LoadDataFromLevel(LevelTableData data)
		{
			if (data == null)
			{
				return;
			}
			Id = data.id;
			doesRotate = data.doRot;
			rotationSpeed = data.rotSpd;
			movesHorizontal = data.movH;
			moveHorizontalMin = data.movHMin;
			moveHorizontalMax = data.movHMax;
			initialHorizontalDirection = data.dirH;
			horizontalMoveSpeed = data.movSpdH;
			movesVertical = data.movV;
			moveVerticalMin = data.movVMin;
			moveVerticalMax = data.movVMax;
			initialVerticalDirection = data.dirV;
			verticalMoveSpeed = data.movSpdV;
			SetDimensions(data.dim.x, data.dim.y, data.dim.z);
			PickRopeAlternative();
		}

		public void UpdateBottomVisuals()
		{
			bool moving = DoesMove();
			if (tableBottomNormal != null)
			{
				tableBottomNormal.gameObject.SetActive(!moving);
			}
			if (tableBottomWheels != null)
			{
				tableBottomWheels.gameObject.SetActive(moving);
			}
		}

		private void PickRopeAlternative()
		{
			if (ropeAlternatives == null || ropeAlternatives.Count == 0)
			{
				return;
			}

			int pick = Mathf.Abs(Id) % ropeAlternatives.Count;
			for (int i = 0; i < ropeAlternatives.Count; i++)
			{
				if (ropeAlternatives[i] != null)
				{
					ropeAlternatives[i].SetActive(i == pick);
				}
			}
		}

		public float GetMaxObjectX()
		{
			return width * 0.5f;
		}
	}
}
