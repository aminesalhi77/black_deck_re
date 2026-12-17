namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class StatBlock : BaseElement
{
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text valueText; //Field offset: 0x38
	[SerializeField]
	private GameObject badState; //Field offset: 0x40

	public StatBlock() { }

	public void Setup(string title, string value, bool isBadState) { }

}

