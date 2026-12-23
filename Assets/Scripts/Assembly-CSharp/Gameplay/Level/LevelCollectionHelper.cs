using System.Collections.Generic;

namespace Gameplay.Level
{
	public static class LevelCollectionHelper
	{
		public static string ExternalForcedCollectionName;

		public const string DefaultCollectionName = "prod-14";

		public static HashSet<string> IncludedCollectionsForProd;

		public static string ForcedCollectionName => null;

		public static string GetConfiguredCollection()
		{
			return null;
		}

		public static string GetCollectionToUse()
		{
			return null;
		}

		public static bool HasLocalCollection(string collection)
		{
			return false;
		}

		public static string GetLevelJson(int levelIndex)
		{
			return null;
		}

		public static string GetExtractedCollectionPath(string collection)
		{
			return null;
		}

		private static string GetExtractedLevelPath(int levelIndex, string collection)
		{
			return null;
		}

		public static LevelCollectionMetaData GetMetaData()
		{
			return null;
		}

		public static LevelCollectionMetaData GetMetaDataForCollection(string collection)
		{
			return null;
		}
	}
}
