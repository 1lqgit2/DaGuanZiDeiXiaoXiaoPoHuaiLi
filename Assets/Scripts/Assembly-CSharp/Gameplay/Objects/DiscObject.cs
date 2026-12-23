using Audio;
using Gameplay.Collisions;
using Level;
using UnityEngine;

namespace Gameplay.Objects
{
	public class DiscObject : BaseObject
	{
		[Range(0.1f, 10f)]
		[SerializeField]
		private float diameter;

		public override void Initialize(LevelObjectData objectData)
		{
		}

		private void OnValidate()
		{
		}

		private void Resize()
		{
		}

		public override void SetObjectMass()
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

		public override BallObjectCollisionResult OnBallHit(BallObjectCollision collision)
		{
			return default(BallObjectCollisionResult);
		}

		public override LevelObjectData GetDataForLevel()
		{
			return null;
		}

		public override void DestroyByTnt()
		{
		}

		public override void DestroyByRocket()
		{
		}
	}
}
