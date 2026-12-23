using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Popups
{
	public abstract class BasePopup : MonoBehaviour
	{
		private Sequence _activePopupOpenSequence;

		public abstract void Prepare(Dictionary<string, object> openParameters);

		public virtual void Open()
		{
			gameObject.SetActive(true);
			transform.SetAsLastSibling();
			PlayPopupOpenAnimation();
		}

		public virtual void Close()
		{
			KillPopupOpenAnimation();
			gameObject.SetActive(false);
		}

		public virtual void PlayPopupOpenAnimation()
		{
		}

		public void KillPopupOpenAnimation()
		{
			if (_activePopupOpenSequence != null && _activePopupOpenSequence.IsActive())
			{
				_activePopupOpenSequence.Kill();
			}
			_activePopupOpenSequence = null;
		}
	}
}
