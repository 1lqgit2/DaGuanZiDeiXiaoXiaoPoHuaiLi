using System;
using System.Collections.Generic;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Collisions
{
	[RequireComponent(typeof(Collider))]
	[DisallowMultipleComponent]
	public class ContactNode : MonoBehaviour
	{
		[NonSerialized]
		public IContactNodeOwner MasterObject;

		public Rigidbody rb;

		private readonly HashSet<ContactNode> _neighbors;

		public ContactNodeType nodeType;

		public IEnumerable<ContactNode> Neighbors => null;

		public void SetType(ContactNodeType type)
		{
		}

		private void Awake()
		{
		}

		private void OnCollisionEnter(Collision c)
		{
		}

		private void OnCollisionStay(Collision c)
		{
		}

		private void OnCollisionExit(Collision c)
		{
		}

		private void TryAddNeighbor(Rigidbody otherRb)
		{
		}

		private void TryRemoveNeighbor(Rigidbody otherRb)
		{
		}
	}
}
