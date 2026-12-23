using System;
using Gameplay.Objects;
using Util;

namespace Level
{
	[Serializable]
	public class LevelObjectData
	{
		public int tableId;

		public ObjectType type;

		public FloatTriplet size;

		public FloatTriplet pos;

		public FloatQuartet rot;
	}
}
