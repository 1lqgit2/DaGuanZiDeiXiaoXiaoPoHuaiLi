using System.Collections.Generic;
using Inventory;

namespace Gameplay
{
	public static class PrelevelBoosterHelper
	{
		private static List<PrelevelBoosterType> _selectionList;

		private static Dictionary<PrelevelBoosterType, int> _unlockLevelMap;

		public static void SetSelection(List<PrelevelBoosterType> selectedTypes)
		{
		}

		public static List<PrelevelBoosterType> GetSelection()
		{
			return null;
		}

		public static void ClearSelection()
		{
		}

		public static int GetUnlockLevelForType(PrelevelBoosterType type)
		{
			return 0;
		}

		public static bool ShouldShowPrelevelTutorial(PrelevelBoosterType type, int level)
		{
			return false;
		}

		public static void MarkPrelevelTutorialDone(PrelevelBoosterType type)
		{
		}

		public static InventoryItemType ToInventoryItemType(this PrelevelBoosterType type)
		{
			return default(InventoryItemType);
		}
	}
}
