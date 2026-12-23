using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Particles
{
	public class ParticlePlayer : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] particleObjectPrefabs;

		[SerializeField]
		private ParticleSystem[] systems;

		private List<ParticleObject> _activeParticleObjects;

		public void Play(ParticleType type, Vector3 worldPos, Quaternion worldRotation, Vector3 spawnVelocity)
		{
		}

		private void PlayParticleObjects(Vector3 worldPos, Quaternion worldRotation, Vector3 spawnVelocity)
		{
		}

		public void OnParticleObjectDestroyed(ParticleObject particleObject)
		{
		}

		public void GatherParticleSystems()
		{
		}

		public bool AnyParticleObjectsAlive()
		{
			return false;
		}
	}
}
