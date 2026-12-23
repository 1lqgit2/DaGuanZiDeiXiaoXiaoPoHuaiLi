using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Collisions
{
	public class BreakableTrigger : MonoBehaviour
	{
		private BaseObject _objectInstance;

		private Collider _collider;

		private Rigidbody _masterRb;

		public void Init(BaseObject objectInstance, Collider colliderToCopy, Rigidbody rb)
		{
		}

		public BaseObject GetObjectInstance()
		{
			return null;
		}

		public Collider GetCollider()
		{
			return null;
		}

		public Rigidbody GetMasterRb()
		{
			return null;
		}
	}
}
