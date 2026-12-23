using Level;
using UnityEngine;

namespace Gameplay.Obstacle
{
	public class Blocker : MonoBehaviour
	{
		[SerializeField]
		private Transform rotatingPart;

		[SerializeField]
		private Collider partCollider;

		[SerializeField]
		private Collider poleCollider;

		[SerializeField]
		private LevelBlockerData data;

		private float _positionT;

		private Vector3 _rotationVector;

		private int _positionChangeDirection;

		public void Init()
		{
		}

		private void OnValidate()
		{
		}

		public void SetData(LevelBlockerData levelBlockerData)
		{
		}

		public LevelBlockerData GetDataForLevel()
		{
			return null;
		}

		private void Update()
		{
		}

		private Vector3 GetPositionByT(float t)
		{
			return default(Vector3);
		}
	}
}
