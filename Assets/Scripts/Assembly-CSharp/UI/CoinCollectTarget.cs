using System;
using UnityEngine;

namespace UI
{
	public class CoinCollectTarget : MonoBehaviour
	{
		[SerializeField]
		private RectTransform targetTransform;

		[SerializeField]
		private GameObject coinCollectPrefab;

		[SerializeField]
		private GameObject amountTextPrefab;

		[SerializeField]
		private ParticleSystem hitParticle;

		[SerializeField]
		private RectTransform scaledTransform;

		[SerializeField]
		private AnimationCurve collectXCurve;

		[SerializeField]
		private AnimationCurve collectYCurve;

		public void Play(int count, float windowLength, int shownCount, Action onSingleHit, Action onLastHit)
		{
		}
	}
}
