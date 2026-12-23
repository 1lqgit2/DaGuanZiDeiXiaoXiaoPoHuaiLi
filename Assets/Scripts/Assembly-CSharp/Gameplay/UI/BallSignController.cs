using Level;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI
{
	public class BallSignController : MonoBehaviour
	{
		[SerializeField]
		private GameObject stagedRoot;

		[SerializeField]
		private GameObject nonStagedRoot;

		[SerializeField]
		[Header("Staged")]
		private TextMeshProUGUI stagedBallsText;

		[SerializeField]
		private TextMeshProUGUI stagedBallsTitleText;

		[SerializeField]
		private GameObject staged2Root;

		[SerializeField]
		private GameObject staged3Root;

		[SerializeField]
		private Image staged2Fill;

		[SerializeField]
		private Image staged3Fill;

		[Header("Non-Staged")]
		[SerializeField]
		private TextMeshProUGUI nonStagedBallsText;

		[SerializeField]
		private TextMeshProUGUI nonStagedBallsTitleText;

		[SerializeField]
		[Header("Refs for Difficulty")]
		private Image nonStagedBGImage;

		[SerializeField]
		private Image stagedBGImage;

		[SerializeField]
		private System.Collections.Generic.List<Image> ballsTextBGImages;

		[SerializeField]
		private Image dots2BGImage;

		[SerializeField]
		private Image dots3BGImage;

		[Header("Difficulty sprites")]
		[SerializeField]
		private Sprite[] nonStagedBGSprites;

		[SerializeField]
		private Sprite[] stagedBGSprites;

		[SerializeField]
		private Sprite[] ballsTextBGSprites;

		[SerializeField]
		private Sprite[] dots2BGSprites;

		[SerializeField]
		private Sprite[] dots3BGSprites;

		[SerializeField]
		[Header("Difficulty text materials")]
		private Material[] textMaterials;

		private const float Staged2Value0 = 0.45f;

		private const float Staged3Value0 = 0.297f;

		private const float Staged3Value1 = 0.634f;

		private Image _activeFillImage;

		private int _stageCount;

		public void Init(LevelData levelData)
		{
			_stageCount = levelData != null ? Mathf.Max(1, levelData.GetStageCount()) : 1;
			bool staged = _stageCount > 1;

			if (stagedRoot != null) stagedRoot.SetActive(staged);
			if (nonStagedRoot != null) nonStagedRoot.SetActive(!staged);

			if (staged2Root != null) staged2Root.SetActive(_stageCount == 2);
			if (staged3Root != null) staged3Root.SetActive(_stageCount >= 3);

			if (stagedBallsTitleText != null) stagedBallsTitleText.text = "球数";
			if (nonStagedBallsTitleText != null) nonStagedBallsTitleText.text = "球数";

			UpdateImagesForDifficulty(levelData != null ? levelData.difficulty : LevelDifficulty.Normal);

			int moves = levelData != null ? Mathf.Max(0, levelData.moveCount) : 0;
			UpdateRemainingMoves(moves);
		}

		private void UpdateImagesForDifficulty(LevelDifficulty difficulty)
		{
			int idx = Mathf.Clamp((int)difficulty, 0, 2);
			SetSprite(nonStagedBGImage, nonStagedBGSprites, idx);
			SetSprite(stagedBGImage, stagedBGSprites, idx);
			SetSprite(dots2BGImage, dots2BGSprites, idx);
			SetSprite(dots3BGImage, dots3BGSprites, idx);
			if (ballsTextBGImages != null && ballsTextBGSprites != null && ballsTextBGSprites.Length > idx)
			{
				foreach (var img in ballsTextBGImages)
				{
					if (img != null) img.sprite = ballsTextBGSprites[idx];
				}
			}
			if (textMaterials != null && textMaterials.Length > idx)
			{
				var mat = textMaterials[idx];
				if (stagedBallsText != null && mat != null) stagedBallsText.fontSharedMaterial = mat;
				if (nonStagedBallsText != null && mat != null) nonStagedBallsText.fontSharedMaterial = mat;
			}
		}

		private static void SetSprite(Image img, Sprite[] sprites, int idx)
		{
			if (img != null && sprites != null && sprites.Length > idx && sprites[idx] != null)
			{
				img.sprite = sprites[idx];
			}
		}

		public void Fill(int stageIndex, float duration)
		{
			if (_stageCount == 2 && staged2Fill != null)
			{
				_activeFillImage = staged2Fill;
				staged2Fill.fillAmount = Staged2Value0;
			}
			else if (_stageCount >= 3 && staged3Fill != null)
			{
				_activeFillImage = staged3Fill;
				staged3Fill.fillAmount = stageIndex <= 0 ? Staged3Value0 : Staged3Value1;
			}
		}

		public void UpdateRemainingMoves(int moves)
		{
			string text = Mathf.Max(0, moves).ToString();
			if (nonStagedRoot != null && nonStagedRoot.activeInHierarchy && nonStagedBallsText != null)
			{
				nonStagedBallsText.text = text;
			}
			if (stagedRoot != null && stagedRoot.activeInHierarchy && stagedBallsText != null)
			{
				stagedBallsText.text = text;
			}
			// 两边都写一份，避免根节点显隐状态不一致
			if (nonStagedBallsText != null) nonStagedBallsText.text = text;
			if (stagedBallsText != null) stagedBallsText.text = text;
		}
	}
}
