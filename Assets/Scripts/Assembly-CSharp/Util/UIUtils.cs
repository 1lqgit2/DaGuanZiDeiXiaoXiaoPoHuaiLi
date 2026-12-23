using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Util
{
	public static class UIUtils
	{
		public static bool IsPointerOverUIElement()
		{
			return false;
		}

		private static List<RaycastResult> GetEventSystemRayCastResults()
		{
			return null;
		}

		public static Canvas GetRootCanvas(this RectTransform rt)
		{
			return null;
		}
	}
}
