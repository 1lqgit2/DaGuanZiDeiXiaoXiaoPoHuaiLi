using System.Collections.Generic;
using Menu.Leaderboard;
using UnityEngine;

namespace Menu.Page
{
	public class LeaderboardPage : BasePage
	{
		private enum LeaderboardMode
		{
			World = 0,
			Country = 1
		}

		[SerializeField]
		private GameObject itemPrefab;

		[SerializeField]
		private Transform contentRoot;

		[SerializeField]
		private GameObject worldTabHider;

		[SerializeField]
		private GameObject countryTabHider;

		[SerializeField]
		private FlowButton worldTabButton;

		[SerializeField]
		private FlowButton countryTabButton;

		private List<LeaderboardItem> _items;

		private LeaderboardMode? _currentMode;

		private bool _preparedOnce;

		public override void Prepare()
		{
		}

		private void UpdateLeaderboard()
		{
		}

		private LeaderboardData GetMockData(LeaderboardMode mode)
		{
			return null;
		}

		private void SelectMode(LeaderboardMode mode)
		{
		}
	}
}
