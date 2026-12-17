namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MessageElement : PoolElement, ILoadingScrollView
{
	private IFeatureArena _featureArena; //Field offset: 0x50
	[SerializeField]
	private GameObject loadingState; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup loadingCanvasGroup; //Field offset: 0x60
	[SerializeField]
	private RectTransform loadingRectTransform; //Field offset: 0x68
	private IBaseChatMessage _chatMessage; //Field offset: 0x70
	private BaseMessagePanel _messagePanel; //Field offset: 0x78
	private Nullable<Boolean> _isLoading; //Field offset: 0x80
	private Tween _loadingStartTween; //Field offset: 0x88

	[Nullable(2)]
	public IBaseChatMessage ChatMessage
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public override bool IsLoadingNext
	{
		 get { } //Length: 128
	}

	public override bool IsLoadingPrev
	{
		 get { } //Length: 124
	}

	public bool IsLoadingState
	{
		 get { } //Length: 60
	}

	public MessageElement() { }

	[CompilerGenerated]
	private void <LoadingStart>b__19_0() { }

	[NullableContext(2)]
	public IBaseChatMessage get_ChatMessage() { }

	public override bool get_IsLoadingNext() { }

	public override bool get_IsLoadingPrev() { }

	public bool get_IsLoadingState() { }

	public float GetLoadingHeight() { }

	private void LoadingShow() { }

	public override void LoadingStart() { }

	public virtual void OnCreate() { }

	private void ResetAnimation() { }

	public virtual void ResetElement() { }

	public void Setup(IBaseChatMessage chatMessage, Nullable<Boolean> isLoading = null) { }

}

