using System.Collections.Generic;
using Audio;
using Gameplay.Collisions;
using Gameplay.Particles;
using UnityEngine;

namespace Gameplay.Objects
{
	public class BreakableObject : BaseObject
	{
		public enum BreakSource
		{
			Ground = 0,
			Ball = 1,
			Tnt = 2
		}

		private const float BreakSpeedThreshold = 18f;

		private static readonly Dictionary<(ObjectType type, int volume, BreakSource source), ParticleType> JamJarBreakParticles;

		protected override int GetLayer()
		{
			return 0;
		}

		public override Audio.AudioType GetHitAudioType()
		{
			return default(Audio.AudioType);
		}

		protected override void Start()
		{
		}

		private void CreateTrigger()
		{
		}

		protected override void OnGroundHit(Collision collision)
		{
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

		private void Break(BreakSource breakSource)
		{
		}
	}
}
