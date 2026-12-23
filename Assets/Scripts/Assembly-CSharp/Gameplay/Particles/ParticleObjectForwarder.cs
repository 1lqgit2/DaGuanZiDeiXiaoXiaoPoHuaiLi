using UnityEngine;

namespace Gameplay.Particles
{
	public class ParticleObjectForwarder : MonoBehaviour
	{
		private ParticleObject _master;

		private int _index;

		public void Init(ParticleObject master, int index)
		{
		}

		private void OnCollisionEnter(Collision other)
		{
		}
	}
}
