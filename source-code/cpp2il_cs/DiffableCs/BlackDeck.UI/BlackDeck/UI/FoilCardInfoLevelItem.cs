namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FoilCardInfoLevelItem : PoolElement
{
	[SerializeField]
	private GameObject levelOpenPanel; //Field offset: 0x50
	[SerializeField]
	private GameObject levelClosePanel; //Field offset: 0x58
	[SerializeField]
	[Space]
	private TMP_Text foilOpenLevelText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text foilCloseLevelText; //Field offset: 0x68
	[SerializeField]
	[Space]
	private TMP_Text firstStatText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text secondStatText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text thirdStatText; //Field offset: 0x80
	[SerializeField]
	[Space]
	private GameObject highlightPanel; //Field offset: 0x88
	[SerializeField]
	[Space]
	private Image lockStateImage; //Field offset: 0x90
	[SerializeField]
	[Space]
	private Image topLineImage; //Field offset: 0x98
	private readonly string _levelFormat; //Field offset: 0xA0
	private readonly string _statFormat; //Field offset: 0xA8
	private readonly string _statLocKey; //Field offset: 0xB0

	public FoilCardInfoLevelItem() { }

	public virtual void ResetElement() { }

	public void Setup(FoilCardInfoPopUpDynamicController controller) { }

}

