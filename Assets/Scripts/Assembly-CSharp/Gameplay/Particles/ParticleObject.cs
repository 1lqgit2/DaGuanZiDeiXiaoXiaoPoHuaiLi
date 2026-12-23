using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Particles
{
	public class ParticleObject : MonoBehaviour
	{
		[SerializeField]
		private List<MeshRenderer> meshRenderers;

		[SerializeField]
		private List<Rigidbody> rbs;

		[SerializeField]
		private float lifetime;

		[SerializeField]
		[Header("Movement")]
		private Vector3 minMovement;

		[SerializeField]
		private Vector3 maxMovement;

		[Header("Size")]
		[SerializeField]
		private AnimationCurve sizeOverLifetimeX;

		[SerializeField]
		private AnimationCurve sizeOverLifetimeY;

		[SerializeField]
		private AnimationCurve sizeOverLifetimeZ;

		[Header("Rotation")]
		[SerializeField]
		private Vector3 minRotation;

		[SerializeField]
		private Vector3 maxRotation;

		[Header("Color")]
		[SerializeField]
		private Gradient colorOverLifetime;

		[Header("Physics")]
		[SerializeField]
		private float gravityScale;

		[SerializeField]
		private float bounce;

		[SerializeField]
		private float dampen;

		[SerializeField]
		private float velocityFromObjectMultiplier;

		private ParticlePlayer _attachedPlayer;

		private float _fixedUpdateTimer;

		private float _updateTimer;

		private List<Material> _materials;

		private List<Transform> _transforms;

		private float _lifeNormalized;

		private float[] _lastYVelocities;

		private bool[] _collidedOnceList;

		private Vector3[] _pendingVelocityChanges;

		private List<Color> _startingColors;

		private List<Vector3> _startingSizes;

		private readonly int _colorProperty;

		private static int _particleObjectLayer;

		private static int _groundHitParticleObjectLayer;

		private Vector3 _spawnVelocity;

		public void SetSpawnVelocity(Vector3 velocity)
		{
		}

		public void SetPlayer(ParticlePlayer player)
		{
		}

		public void Play()
		{
		}

		private void FixedUpdate()
		{
		}

		private void Update()
		{
		}

		public void OnCollision(Collision collision, int objectIndex)
		{
		}

		private float GetPassedTime()
		{
			return 0f;
		}

		private float GetNormalizedTime()
		{
			return 0f;
		}

		public void GatherAndSaveRefs()
		{
		}

		private void GatherRecursive(Transform parent, List<MeshRenderer> rendList, List<Rigidbody> rbList)
		{
		}
	}
}
