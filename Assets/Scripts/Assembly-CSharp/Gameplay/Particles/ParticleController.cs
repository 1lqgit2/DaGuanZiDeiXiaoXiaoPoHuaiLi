using System.Collections.Generic;
using Service;
using UnityEngine;

namespace Gameplay.Particles
{
	public class ParticleController : ServiceMonoBehaviour
	{
		private ParticleData _data;

		private readonly Dictionary<ParticleType, ParticlePlayer> _cache;

		public void Initialize()
		{
		}

		private ParticlePlayer Spawn(ParticleType type)
		{
			return null;
		}

		public void PlayOnPosition(ParticleType type, Vector3 worldPos, Quaternion worldRotation, Vector3 spawnVelocity)
		{
		}

		public bool IsAnyParticleObjectAlive()
		{
			return false;
		}
	}
}
