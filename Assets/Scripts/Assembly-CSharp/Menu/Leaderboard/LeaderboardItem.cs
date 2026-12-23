using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menu.Leaderboard
{
	public class LeaderboardItem : MonoBehaviour
	{
		[SerializeField]
		private Sprite[] badgeSprites;

		[SerializeField]
		private GameObject badgeGO;

		[SerializeField]
		private Image badgeImage;

		[SerializeField]
		private TextMeshProUGUI rankText;

		[SerializeField]
		private TextMeshProUGUI usernameText;

		[SerializeField]
		private TextMeshProUGUI levelText;

		public void Prepare(LeaderboardDataItem dataItem)
		{
		}
	}
}
