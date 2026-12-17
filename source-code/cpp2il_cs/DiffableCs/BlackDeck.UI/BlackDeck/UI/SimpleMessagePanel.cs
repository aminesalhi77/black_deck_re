namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SimpleMessagePanel : BaseElement
{
	private const float ANIM_SPEED = 200; //Field offset: 0x0
	private const string SPACE_BETWEEN_MESSAGES = "        "; //Field offset: 0x0
	[SerializeField]
	private RectTransform messageRect; //Field offset: 0x30
	[SerializeField]
	private TMP_Text messageText; //Field offset: 0x38
	[SerializeField]
	private bool overrideTextAlignment; //Field offset: 0x40
	private IFeatureArena _featureArena; //Field offset: 0x48
	[Nullable(2)]
	private IBaseChatMessage _chatMessage; //Field offset: 0x50
	[Nullable(2)]
	private Tween _tween; //Field offset: 0x58

	public SimpleMessagePanel() { }

	private string GetMessage(IBaseChatMessage chatMessage) { }

	public virtual void OnCreate() { }

	private void PlayLongMessageAnim(string message) { }

	private void ResetAnim() { }

	public virtual void ResetElement() { }

	[NullableContext(2)]
	public void Setup(IBaseChatMessage chatMessage) { }

	public void SetupEmpty() { }

	public void TryToStartLongMessageAnim() { }

}

