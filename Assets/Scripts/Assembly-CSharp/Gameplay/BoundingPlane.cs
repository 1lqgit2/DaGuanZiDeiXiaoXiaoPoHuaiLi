using System.Collections.Generic;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay
{
	public class BoundingPlane
	{
		private Plane _plane;

		private Bounds _bounds;

		public BoundingPlane(List<BaseObject> objects, List<Table> tables)
		{
		}

		public bool TryCast(Ray ray, out Vector3 hitPosition)
		{
			hitPosition = default(Vector3);
			return false;
		}
	}
}
