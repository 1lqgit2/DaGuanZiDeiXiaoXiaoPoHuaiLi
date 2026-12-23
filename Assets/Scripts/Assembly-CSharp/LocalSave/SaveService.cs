using UnityEngine;

namespace LocalSave
{
	public static class SaveService
	{
		private static readonly string SavePath;

		private static bool _dirty;

		private static bool _suppressDirty;

		private static Coroutine _frameEndCoroutine;

		private static SaveHelper _helper;

		private const float AutoSaveInterval = 1f;

		public static SaveData Data { get; private set; }

		static SaveService()
		{
		}

		private static void CreateHelper()
		{
		}

		private static void StartAutoSave()
		{
		}

		public static void HandleChange(SaveBehaviour saveBehaviour)
		{
		}

		private static void TryScheduleFrameEndSave()
		{
		}

		private static void LoadOrCreate()
		{
		}

		public static void Save()
		{
		}

		public static void Delete()
		{
		}

		private static void ClearRoutines()
		{
		}
	}
}
