namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MessagePanel : BaseMessagePanel
{
	[SerializeField]
	private UserButton userButton; //Field offset: 0x58
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text messageText; //Field offset: 0x68
	[SerializeField]
	private TMP_Text roleText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text timeText; //Field offset: 0x78
	[SerializeField]
	private VerticalLayoutGroup verticalLayoutGroup; //Field offset: 0x80
	[SerializeField]
	private EffectGradientText nameGoldEffect; //Field offset: 0x88
	private IFeatureGuilds _featureGuilds; //Field offset: 0x90
	private IFeatureArena _featureArena; //Field offset: 0x98
	private IFeatureTimer _featureTimer; //Field offset: 0xA0
	private bool _isNotNullUserButton; //Field offset: 0xA8
	private IChatMessageText _message; //Field offset: 0xB0

	public MessagePanel() { }

	public virtual float GetHeight(IBaseChatMessage chatMessage) { }

	private string GetTimeAgoString(TimeSpan passedTime) { }

	public virtual void OnCreate() { }

	private void OnTimerUpdated() { }

	public virtual void ResetElement() { }

	public virtual void Setup(IBaseChatMessage chatMessage) { }

}

