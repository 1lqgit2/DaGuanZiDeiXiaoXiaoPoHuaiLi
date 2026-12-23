using System.Collections.Generic;
using Level;

namespace Gameplay
{
	public class GameplayAnalyticsHelper
	{
		private int _levelIndex;

		private LevelData _levelData;

		private float _levelStartTime;

		private string _tryId;

		private int _egoBoughtCount;

		private int _extraMovesBought;

		private int _egoShowCount;

		private string _collectionName;

		private int _collectionVersion;

		private int _stageCount;

		private List<int> _prelevelBoostersUsed;

		public void LevelStart(int levelIndex, LevelData levelData, List<bool> prelevelBoostersUsed, int remainingObjectCount, float remainingMass, string collectionName, int collectionVersion)
		{
		}

		public void LevelEgoShow(int remainingObjectCount, float remainingMass, int stageIndex)
		{
		}

		public void LevelFail(int remainingObjectCount, float remainingMass, int remainingMoveCount, FailReason reason, int stageIndex)
		{
		}

		public void LevelWin(int remainingMoveCount, int stageIndex)
		{
		}

		public void OnEgoBought(int moves)
		{
		}

		private void IncrementTryCount()
		{
		}

		private void ResetTryCount()
		{
		}

		private string GetFailReasonString(FailReason reason)
		{
			return null;
		}
	}
}
