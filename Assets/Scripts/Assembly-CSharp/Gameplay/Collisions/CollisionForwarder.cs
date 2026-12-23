using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Collisions
{
	public class CollisionForwarder : MonoBehaviour
	{
		private BaseObject _objectInstance;

		public void SetObjectInstance(BaseObject objectInstance)
		{
		}

		private void OnCollisionEnter(Collision collision)
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		public BaseObject GetObjectInstance()
		{
			return null;
		}
	}
}
