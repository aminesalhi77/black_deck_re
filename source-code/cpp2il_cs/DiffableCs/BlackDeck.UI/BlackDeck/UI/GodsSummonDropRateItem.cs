namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsSummonDropRateItem : BaseElement
{
	[SerializeField]
	private TMP_Text dropRateText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text quantityDropRateText; //Field offset: 0x38

	public GodsSummonDropRateItem() { }

	public void Setup(float dropRate, IConfigGodsSummonDropType config) { }

}

