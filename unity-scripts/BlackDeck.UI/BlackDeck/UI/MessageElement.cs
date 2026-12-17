using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class MessageElement : PoolElement, ILoadingScrollView
{
	private IFeatureArena _featureArena;

	[SerializeField]
	private GameObject loadingState;

	[SerializeField]
	private CanvasGroup loadingCanvasGroup;

	[SerializeField]
	private RectTransform loadingRectTransform;

	private IBaseChatMessage _chatMessage;

	private BaseMessagePanel _messagePanel;

	private bool? _isLoading;

	private Tween _loadingStartTween;

	public IBaseChatMessage? ChatMessage => null;

	public bool IsLoadingState => false;

	public bool IsLoadingPrev => false;

	public bool IsLoadingNext => false;

	public override void OnCreate()
	{
	}

	public void Setup(IBaseChatMessage chatMessage, bool? isLoading = null)
	{
	}

	public override void ResetElement()
	{
	}

	public void LoadingStart()
	{
	}

	public float GetLoadingHeight()
	{
		return 0f;
	}

	private void LoadingShow()
	{
	}

	private void ResetAnimation()
	{
	}
}
