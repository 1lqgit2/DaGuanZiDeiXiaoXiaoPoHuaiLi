using System.Collections.Generic;
using Gameplay.Objects;

namespace Gameplay.GameplayTutorial.GenericItemTutorial
{
	public static class GenericItemTutorialMap
	{
		private static Dictionary<ObjectType, GenericItemTutorialType> _map;

		public static GenericItemTutorialType GetTutorialTypeToShow(ObjectType objectType)
		{
			return default(GenericItemTutorialType);
		}
	}
}
