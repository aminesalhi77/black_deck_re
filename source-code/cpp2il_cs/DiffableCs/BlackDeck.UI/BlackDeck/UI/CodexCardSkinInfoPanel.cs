namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CodexCardSkinInfoPanel : BaseElement
{
	[SerializeField]
	private CanvasGroup selfCanvasGroup; //Field offset: 0x30
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x38

	public CodexCardSkinInfoPanel() { }

	public virtual void ResetElement() { }

	public void Setup(int count) { }

}

