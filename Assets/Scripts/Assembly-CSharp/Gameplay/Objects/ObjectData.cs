using System.Collections.Generic;
using UnityEngine;
using Util;

namespace Gameplay.Objects
{
	[CreateAssetMenu(fileName = "ObjectData", menuName = "Flow/Object Data", order = 0)]
	public class ObjectData : ScriptableObject
	{
		public List<ObjectDataItem> items;

		public GameObject tablePrefab;

		public GameObject blockerPrefab;

		public GameObject Get(ObjectType type, FloatTriplet size)
		{
			if (items == null || items.Count == 0)
			{
				return null;
			}

			GameObject closest = null;
			float bestDist = float.MaxValue;

			for (int i = 0; i < items.Count; i++)
			{
				var item = items[i];
				if (item == null || item.prefab == null || item.type != type)
				{
					continue;
				}

				if (item.size == size)
				{
					return item.prefab;
				}

				// 尺寸不完全匹配时取最近变体，避免整关空物体
				float dx = item.size.x - size.x;
				float dy = item.size.y - size.y;
				float dz = item.size.z - size.z;
				float dist = dx * dx + dy * dy + dz * dz;
				if (dist < bestDist)
				{
					bestDist = dist;
					closest = item.prefab;
				}
			}

			return closest;
		}
	}
}
