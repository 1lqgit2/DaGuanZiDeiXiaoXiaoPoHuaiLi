using System.Collections.Generic;

namespace Gameplay.Objects
{
	public static class ObjectMassMaps
	{
		public static readonly Dictionary<(ObjectType type, int volume), float> MassMap;

		private static readonly float MinMass;

		private static readonly float MaxMass;

		static ObjectMassMaps()
		{
		}

		public static float GetNormalizedMass(ObjectType type, int volume)
		{
			return 0f;
		}

		public static float GetRemainingObjectMass(ObjectType type, float volume)
		{
			return 0f;
		}
	}
}
