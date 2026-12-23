using Audio;
using Haptics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

[RequireComponent(typeof(RectTransform))]
public class FlowButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	[SerializeField]
	private bool interactable = true;

	[Header("Animation")]
	[SerializeField]
	private AnimationClip idleClip;

	[SerializeField]
	private AnimationClip selectedClip;

	[SerializeField]
	private AnimationClip disabledClip;

	private const string IdleClipName = "Idle";
	private const string SelectedClipName = "Selected";
	private const string DisabledClipName = "Disabled";

	[Header("Click Feedback")]
	[SerializeField]
	private HapticType hapticTypeOnClick;

	[SerializeField]
	private Audio.AudioType audioTypeOnClick;

	[SerializeField]
	private UnityEvent onClick = new UnityEvent();

	private UnityEvent _onClickDown = new UnityEvent();
	private UnityEvent _onClickUp = new UnityEvent();
	private Animation _animationComponent;

	public bool Interactable
	{
		get => interactable;
		set
		{
			interactable = value;
			UpdateVisualState();
		}
	}

	public UnityEvent OnClick => onClick ??= new UnityEvent();
	public UnityEvent OnClickDown => _onClickDown ??= new UnityEvent();
	public UnityEvent OnClickUp => _onClickUp ??= new UnityEvent();

	private void Awake()
	{
		if (onClick == null)
		{
			onClick = new UnityEvent();
		}
		if (_onClickDown == null)
		{
			_onClickDown = new UnityEvent();
		}
		if (_onClickUp == null)
		{
			_onClickUp = new UnityEvent();
		}
	}

	private void OnEnable()
	{
		EnsureAnimationComponent();
		UpdateVisualState();
	}

	private void EnsureAnimationComponent()
	{
		_animationComponent = GetComponent<Animation>();
	}

	private void EnsureClips()
	{
	}

	private void TryAddClip(AnimationClip clip, string clipName)
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (!interactable)
		{
			return;
		}
		OnClickDown.Invoke();
		PlayClip(SelectedClipName, selectedClip);
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (!interactable)
		{
			return;
		}
		OnClickUp.Invoke();
		UpdateVisualState();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!interactable)
		{
			return;
		}
		OnClick.Invoke();
		PlayHaptics();
		PlayAudio();
	}

	private void UpdateVisualState()
	{
		if (!interactable)
		{
			PlayClip(DisabledClipName, disabledClip);
		}
		else
		{
			PlayClip(IdleClipName, idleClip);
		}
	}

	private bool PlayClip(string clipName, AnimationClip clip)
	{
		if (_animationComponent == null || clip == null)
		{
			return false;
		}
		_animationComponent.clip = clip;
		_animationComponent.Play();
		return true;
	}

	private void PlayHaptics()
	{
	}

	private void PlayAudio()
	{
	}
}
