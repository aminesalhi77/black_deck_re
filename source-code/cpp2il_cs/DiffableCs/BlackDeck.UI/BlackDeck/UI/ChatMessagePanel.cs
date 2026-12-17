namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ChatMessagePanel : BaseElement
{
	private const float CHANGE_MESSAGE_DURATION = 1.2; //Field offset: 0x0
	[SerializeField]
	private SimpleMessagePanel simpleMessagePanel_1; //Field offset: 0x30
	[SerializeField]
	private SimpleMessagePanel simpleMessagePanel_2; //Field offset: 0x38
	private IFeatureTransitionTooltips _featureTransitionTooltips; //Field offset: 0x40
	private IFeatureGuildChat _featureGuildChat; //Field offset: 0x48
	[Nullable(2)]
	private IBaseChatMessage _lastMessage; //Field offset: 0x50
	[Nullable(2)]
	private Tween _tween; //Field offset: 0x58

	public ChatMessagePanel() { }

	public virtual void OnCreate() { }

	private void OnMessageChangedHandler() { }

	public void OpenGuildChatOnClick() { }

	private void PlayChangeMessageAnim() { }

	private void PlayChangeMessageAnimComplete() { }

	private void ResetAnim() { }

	public virtual void ResetElement() { }

	public void Setup() { }

}

