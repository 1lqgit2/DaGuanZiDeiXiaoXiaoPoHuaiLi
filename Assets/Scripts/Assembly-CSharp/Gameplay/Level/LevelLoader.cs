using System;
using System.Collections.Generic;
using System.IO;
using Gameplay.Objects;
using Level;
using Util;
using UnityEngine;

namespace Gameplay.Level
{
	public static class LevelLoader
	{
		public static bool LoopActive;
		public static bool ForceLocal = true;

		private const string DefaultCollection = "prod-14";

		public static LevelData GetLevel(int index)
		{
			int levelNumber = GetLevelNumber(index);
			string collection = PlayerPrefs.GetString("level_collection", DefaultCollection);
			if (string.IsNullOrEmpty(collection))
			{
				collection = DefaultCollection;
			}

			string resourcePath = $"levels/{collection}/Level{levelNumber}";
			string json = LoadJsonText(resourcePath, collection, levelNumber);
			if (string.IsNullOrEmpty(json))
			{
				Debug.LogError($"[LevelLoader] Missing level json: {resourcePath}");
				return null;
			}

			json = json.Trim().TrimStart('\uFEFF');

			// JsonUtility 对 List<> 支持不稳，用数组 DTO 再转成 LevelData
			LevelData data = null;
			try
			{
				var dto = JsonUtility.FromJson<LevelDataDto>(json);
				data = ToLevelData(dto);
			}
			catch (Exception e)
			{
				Debug.LogWarning($"[LevelLoader] JsonUtility DTO failed Level{levelNumber}: {e.Message}");
			}

			if (data == null || data.stages == null || data.stages.Count == 0)
			{
				Debug.LogError(
					$"[LevelLoader] Deserialize failed Level{levelNumber}. jsonLen={json.Length}, head={json.Substring(0, Math.Min(120, json.Length))}");
				return null;
			}

			if (data.levelIndex <= 0)
			{
				data.levelIndex = levelNumber;
			}

			Debug.Log($"[LevelLoader] OK Level{levelNumber}, stages={data.stages.Count}, objects={data.stages[0]?.objects?.Count ?? 0}");
			return data;
		}

		private static LevelData ToLevelData(LevelDataDto dto)
		{
			if (dto == null)
			{
				return null;
			}

			var data = new LevelData
			{
				levelIndex = dto.levelIndex,
				moveCount = dto.moveCount,
				difficulty = (LevelDifficulty)dto.difficulty,
				stages = new List<LevelStageData>()
			};

			if (dto.stages == null)
			{
				return data;
			}

			foreach (var stageDto in dto.stages)
			{
				if (stageDto == null)
				{
					continue;
				}

				var stage = new LevelStageData
				{
					objects = new List<LevelObjectData>(),
					tables = new List<LevelTableData>(),
					blockers = new List<LevelBlockerData>()
				};

				if (stageDto.objects != null)
				{
					foreach (var o in stageDto.objects)
					{
						if (o == null) continue;
						stage.objects.Add(new LevelObjectData
						{
							tableId = o.tableId,
							type = (ObjectType)o.type,
							size = new FloatTriplet(o.size.x, o.size.y, o.size.z),
							pos = new FloatTriplet(o.pos.x, o.pos.y, o.pos.z),
							rot = new FloatQuartet(o.rot.x, o.rot.y, o.rot.z, o.rot.w)
						});
					}
				}

				if (stageDto.tables != null)
				{
					foreach (var t in stageDto.tables)
					{
						if (t == null) continue;
						stage.tables.Add(new LevelTableData
						{
							id = t.id,
							pos = new FloatTriplet(t.pos.x, t.pos.y, t.pos.z),
							rot = new FloatQuartet(t.rot.x, t.rot.y, t.rot.z, t.rot.w),
							scl = new FloatTriplet(t.scl.x, t.scl.y, t.scl.z),
							dim = new FloatTriplet(t.dim.x, t.dim.y, t.dim.z),
							doRot = t.doRot,
							rotSpd = t.rotSpd,
							movH = t.movH,
							movHMin = t.movHMin,
							movHMax = t.movHMax,
							dirH = (HorizontalDirection)t.dirH,
							movSpdH = t.movSpdH,
							movV = t.movV,
							movVMin = t.movVMin,
							movVMax = t.movVMax,
							dirV = (VerticalDirection)t.dirV,
							movSpdV = t.movSpdV
						});
					}
				}

				data.stages.Add(stage);
			}

			return data;
		}

		private static string LoadJsonText(string resourcePath, string collection, int levelNumber)
		{
			TextAsset asset = Resources.Load<TextAsset>(resourcePath);
			if (asset == null)
			{
				asset = Resources.Load<TextAsset>($"levels/Level{levelNumber}");
			}
			if (asset != null && !string.IsNullOrEmpty(asset.text))
			{
				return asset.text;
			}

			string[] candidates =
			{
				Path.Combine(Application.dataPath, "Resources", "levels", collection, $"Level{levelNumber}.json"),
				Path.Combine(Application.dataPath, "Resources", "levels", $"Level{levelNumber}.json")
			};
			foreach (var path in candidates)
			{
				if (File.Exists(path))
				{
					Debug.Log($"[LevelLoader] Loaded from file: {path}");
					return File.ReadAllText(path);
				}
			}
			return null;
		}

		private static int GetLevelNumber(int index)
		{
			if (index <= 0)
			{
				index = Mathf.Max(1, PlayerPrefs.GetInt("CurrentLevel", 1));
			}
			if (LoopActive)
			{
				return ((index - 1) % 1000) + 1;
			}
			return Mathf.Clamp(index, 1, 1000);
		}

		[Serializable]
		private class LevelDataDto
		{
			public int levelIndex;
			public int moveCount;
			public int difficulty;
			public LevelStageDto[] stages;
		}

		[Serializable]
		private class LevelStageDto
		{
			public LevelObjectDto[] objects;
			public LevelTableDto[] tables;
			public LevelBlockerDto[] blockers;
		}

		[Serializable]
		private class LevelObjectDto
		{
			public int tableId;
			public int type;
			public Vec3 size;
			public Vec3 pos;
			public Vec4 rot;
		}

		[Serializable]
		private class LevelTableDto
		{
			public int id;
			public Vec3 pos;
			public Vec4 rot;
			public Vec3 scl;
			public Vec3 dim;
			public bool doRot;
			public float rotSpd;
			public bool movH;
			public float movHMin;
			public float movHMax;
			public int dirH;
			public float movSpdH;
			public bool movV;
			public float movVMin;
			public float movVMax;
			public int dirV;
			public float movSpdV;
		}

		[Serializable]
		private class LevelBlockerDto
		{
			public int type;
		}

		[Serializable]
		private struct Vec3
		{
			public float x;
			public float y;
			public float z;
		}

		[Serializable]
		private struct Vec4
		{
			public float x;
			public float y;
			public float z;
			public float w;
		}
	}
}
