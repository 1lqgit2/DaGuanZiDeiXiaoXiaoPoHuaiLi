using System;
using System.Collections.Generic;
using Gameplay.Objects;

namespace Level
{
	[Serializable]
	public class LevelData
	{
		public int levelIndex;
		public int moveCount;
		public LevelDifficulty difficulty;
		public List<LevelStageData> stages;

		public int GetStageCount()
		{
			return stages?.Count ?? 0;
		}

		public List<ObjectType> GetDistinctObjectTypes()
		{
			var result = new List<ObjectType>();
			var seen = new HashSet<ObjectType>();
			if (stages == null)
			{
				return result;
			}
			foreach (var stage in stages)
			{
				if (stage?.objects == null)
				{
					continue;
				}
				foreach (var obj in stage.objects)
				{
					if (seen.Add(obj.type))
					{
						result.Add(obj.type);
					}
				}
			}
			return result;
		}
	}
}
