namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsStatPanel : BaseElement
{
	[SerializeField]
	private TMP_Text statValue; //Field offset: 0x30
	[SerializeField]
	private TMP_Text statAltarsValue; //Field offset: 0x38
	[SerializeField]
	private TMP_Text statTotalValue; //Field offset: 0x40
	[SerializeField]
	private string goodFormatString; //Field offset: 0x48

	public GodsStatPanel() { }

	public void Setup(BigNumber value, BigNumber altarsValue, BigNumber totalValue) { }

}

