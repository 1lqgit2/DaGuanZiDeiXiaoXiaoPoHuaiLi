using DG.Tweening;
using UnityEngine;

namespace UI
{
	public class ClockAutoRotator : MonoBehaviour
	{
		[SerializeField]
		private float durationPerQuarter;

		private Sequence _rotateSequence;

		private void OnEnable()
		{
		}
	}
}
