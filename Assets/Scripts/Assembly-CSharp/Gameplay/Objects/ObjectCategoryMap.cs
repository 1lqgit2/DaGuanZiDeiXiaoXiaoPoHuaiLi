using System.Collections.Generic;

namespace Gameplay.Objects
{
	public static class ObjectCategoryMap
	{
		public static Dictionary<ObjectCategory, List<ObjectType>> Map;

		public static ObjectCategory GetCategory(this ObjectType type)
		{
			return default(ObjectCategory);
		}
	}
}
