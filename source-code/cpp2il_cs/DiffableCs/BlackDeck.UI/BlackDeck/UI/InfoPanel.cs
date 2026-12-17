namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class InfoPanel : BaseMessagePanel
{
	[SerializeField]
	private TMP_Text messageText; //Field offset: 0x58
	[SerializeField]
	private VerticalLayoutGroup verticalLayoutGroup; //Field offset: 0x60

	public InfoPanel() { }

	public virtual float GetHeight(IBaseChatMessage chatMessage) { }

	private string GetMessage(IBaseChatMessage chatMessage) { }

	public virtual void Setup(IBaseChatMessage chatMessage) { }

}

