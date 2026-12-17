namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RuleBlock : BaseElement
{
	[SerializeField]
	private RectTransform iconRect; //Field offset: 0x30
	[SerializeField]
	private RectTransform lineRect; //Field offset: 0x38
	[SerializeField]
	private TMP_Text text; //Field offset: 0x40

	public RuleBlock() { }

	public void Setup(string localizeKey, int index) { }

}

