using Audio;
using Gameplay.Collisions;
using Gameplay.Particles;
using UnityEngine;

namespace Gameplay.Objects
{
	public class BasicObject : BaseObject
	{
		private const float IceDynamicFriction = 0.05f;

		private const float IceStaticFriction = 0.05f;

		protected override void Start()
		{
		}

		protected override int GetLayer()
		{
			return 0;
		}

		protected override void OnGroundHit(Collision collision)
		{
		}

		public override Audio.AudioType GetHitAudioType()
		{
			return default(Audio.AudioType);
		}

		private void PlayBreakAudio()
		{
		}

		public override BallObjectCollisionResult OnBallHit(BallObjectCollision collision)
		{
			return default(BallObjectCollisionResult);
		}

		public override void DestroyByTnt()
		{
		}

		public override void DestroyByRocket()
		{
		}

		private ParticleType? GetParticleTypeToPlayOnTntExplode()
		{
			return null;
		}

		private ParticleType? GetParticleTypeToPlay()
		{
			return null;
		}
	}
}
