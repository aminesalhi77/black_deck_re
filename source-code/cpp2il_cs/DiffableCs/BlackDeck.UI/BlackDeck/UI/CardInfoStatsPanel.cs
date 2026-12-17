namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardInfoStatsPanel : BaseElement
{
	[SerializeField]
	private TMP_Text strengthText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text strengthFoilText; //Field offset: 0x38
	[SerializeField]
	private GameObject strengthTextState; //Field offset: 0x40
	[SerializeField]
	private GameObject strengthFoilTextState; //Field offset: 0x48
	[SerializeField]
	private TMP_Text powerText; //Field offset: 0x50
	[SerializeField]
	private AttackTypeIcon attackTypeIcon; //Field offset: 0x58
	[SerializeField]
	private AttackTypeInfoElement attackTypeInfoElement; //Field offset: 0x60
	[SerializeField]
	private TMP_Text patternText; //Field offset: 0x68
	[SerializeField]
	private DownloadImage patternIcon; //Field offset: 0x70
	[SerializeField]
	private InfoElement patternInfo; //Field offset: 0x78

	public TMP_Text PowerText
	{
		 get { } //Length: 8
	}

	public TMP_Text StrengthFoilText
	{
		 get { } //Length: 8
	}

	public TMP_Text StrengthText
	{
		 get { } //Length: 8
	}

	public CardInfoStatsPanel() { }

	public TMP_Text get_PowerText() { }

	public TMP_Text get_StrengthFoilText() { }

	public TMP_Text get_StrengthText() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

}

