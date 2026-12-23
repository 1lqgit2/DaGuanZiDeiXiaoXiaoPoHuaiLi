using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
	public class TMPLinkHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		[SerializeField]
		private TextMeshProUGUI text;

		public void OnPointerClick(PointerEventData eventData)
		{
		}
	}
}
