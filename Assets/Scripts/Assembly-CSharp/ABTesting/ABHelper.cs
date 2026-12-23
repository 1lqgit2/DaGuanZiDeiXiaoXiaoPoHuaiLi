using System.Collections.Generic;

namespace ABTesting
{
	public static class ABHelper
	{
		public static void EvaluateEligibleABs()
		{
		}

		public static string GetAbValueForKey(string controlledKey)
		{
			return null;
		}

		private static void ResolveAB(ABDefinition ab)
		{
		}

		private static PersistedABEntry FindEntry(string abName)
		{
			return null;
		}

		private static ABVariantDefinition GetPersistedVariant(ABDefinition ab)
		{
			return null;
		}

		private static void EnrollIfEligible(ABDefinition ab)
		{
		}

		private static void PromoteHoldoutIfEligible(ABDefinition ab, PersistedABEntry entry)
		{
		}

		private static bool TryAssignVariant(ABDefinition ab, PersistedABEntry entry)
		{
			return false;
		}

		private static void CompleteVariantAssignment(ABDefinition ab, float participationDraw, ABVariantDefinition variant, bool holdoutPromotion)
		{
		}

		private static bool IsParticipant(ABDefinition ab, float random01)
		{
			return false;
		}

		private static ABVariantDefinition AssignVariantFromDraw(ABDefinition ab, float participationDraw)
		{
			return null;
		}

		private static ABVariantDefinition FindVariantById(ABDefinition ab, int variantId)
		{
			return null;
		}

		private static void PersistEntry(PersistedABEntry newEntry)
		{
		}

		private static void SetEntryVariantId(string abName, int variantId)
		{
		}

		public static int GetVariantIndex(List<ABVariantDefinition> variants, float random01)
		{
			return 0;
		}

		public static string GetABDataForAnalytics()
		{
			return null;
		}

		public static List<(string, string)> GetABValuesForAdjust()
		{
			return null;
		}

		public static bool IsUserInVariant(string abName)
		{
			return false;
		}
	}
}
