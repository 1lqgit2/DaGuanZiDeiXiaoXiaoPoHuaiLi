using System.Collections.Generic;
using Service;
using UnityEngine;

namespace Gameplay.Background
{
	public class CloudsController : ServiceMonoBehaviour
	{
		private const int TotalCloudCount = 70;

		private const float CloudsDistance = 89.5f;

		private const float CloudMinY = 19f;

		private const float CloudMaxY = 24f;

		private const float MinAnglePerSecond = 0.2f;

		private const float MaxAnglePerSecond = 0.5f;

		[SerializeField]
		private List<GameObject> cloudPrefabs;

		private Transform[] _cloudTransforms;

		private float[] _rotateSpeeds;

		private Vector3 _pivot;

		private void Start()
		{
		}

		private void SpawnClouds()
		{
		}

		private void Update()
		{
		}
	}
}
