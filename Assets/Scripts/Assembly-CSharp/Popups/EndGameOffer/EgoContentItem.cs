using UnityEngine;

namespace Popups.EndGameOffer
{
	public class EgoContentItem : MonoBehaviour
	{
		[SerializeField]
		private EgoContentType contentType;

		public bool ShouldShow()
		{
			return false;
		}
	}
}
