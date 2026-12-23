using System.Collections.Generic;
using Gameplay.Objects;
using Gameplay.Obstacle;
using UnityEngine;

namespace Gameplay
{
	public class LevelStage
	{
		public Transform RootTransform;

		public List<BaseObject> LiveObjects;

		public List<Table> Tables;

		public List<Blocker> Blockers;

		public void Deactivate()
		{
		}

		public void Activate()
		{
		}
	}
}
