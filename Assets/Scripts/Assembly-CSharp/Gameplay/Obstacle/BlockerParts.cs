using UnityEngine;

namespace Gameplay.Obstacle
{
	public class BlockerParts : MonoBehaviour
	{
		[SerializeField]
		private Transform background;

		[SerializeField]
		private Transform topEdge;

		[SerializeField]
		private Transform bottomEdge;

		[SerializeField]
		private Transform leftEdge;

		[SerializeField]
		private Transform rightEdge;

		[SerializeField]
		private Transform topLeft;

		[SerializeField]
		private Transform bottomLeft;

		[SerializeField]
		private Transform topRight;

		[SerializeField]
		private Transform bottomRight;

		[SerializeField]
		private BoxCollider boxCollider;

		public void Resize(float width)
		{
		}
	}
}
