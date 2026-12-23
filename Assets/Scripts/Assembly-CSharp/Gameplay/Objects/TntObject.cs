using Audio;
using Gameplay.Collisions;
using UnityEngine;

namespace Gameplay.Objects
{
	public class TntObject : BaseObject
	{
		protected override int GetLayer()
		{
			return 0;
		}

		protected override void OnGroundHit(Collision collision)
		{
		}

		public override BallObjectCollisionResult OnBallHit(BallObjectCollision collision)
		{
			return default(BallObjectCollisionResult);
		}

		public override Audio.AudioType GetHitAudioType()
		{
			return default(Audio.AudioType);
		}

		public void PlayExplodeAudio()
		{
		}

		public override void DestroyByTnt()
		{
		}

		public override void DestroyByRocket()
		{
		}

		private void Explode()
		{
		}
	}
}
