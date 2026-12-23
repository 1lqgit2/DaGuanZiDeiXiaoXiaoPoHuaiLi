using UnityEngine;

namespace Util
{
	public static class CustomTypeExtensions
	{
		public static Vector3 ToVector3(this IntTriplet triplet)
		{
			return default(Vector3);
		}

		public static Vector3 ToVector3(this FloatTriplet triplet)
		{
			return default(Vector3);
		}
	}
}
