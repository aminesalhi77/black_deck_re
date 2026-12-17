namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TotalStatPanel : BaseElement
{
	[SerializeField]
	private TMP_Text strenghtStatText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text critDamageStatText; //Field offset: 0x38
	[SerializeField]
	private TMP_Text critChanceStatText; //Field offset: 0x40
	[SerializeField]
	private TMP_Text antiCritDamageStatText; //Field offset: 0x48
	[SerializeField]
	private TMP_Text antiCritChanceStatText; //Field offset: 0x50
	[SerializeField]
	[Space]
	private LayoutElement strenghtStatLayoutElement; //Field offset: 0x58
	[SerializeField]
	private LayoutElement critDamageStatLayoutElement; //Field offset: 0x60
	[SerializeField]
	private LayoutElement critChanceStatLayoutElement; //Field offset: 0x68
	[SerializeField]
	private LayoutElement antiCritDamageStatLayoutElement; //Field offset: 0x70
	[SerializeField]
	private LayoutElement antiCritChanceStatLayoutElement; //Field offset: 0x78
	[SerializeField]
	[Space]
	private float layoutWidthDefault; //Field offset: 0x80
	[SerializeField]
	private float layoutWidthTraitsLocked; //Field offset: 0x84
	[SerializeField]
	[Space]
	private string goodFormatString; //Field offset: 0x88

	public TotalStatPanel() { }

	public void Setup(BigNumber strengthValue, float critDamageValue, float critChanceValue, float antiCritDamageValue, float antiCritChanceValue, bool isFormat = true) { }

	public void Setup() { }

	private void SetupLayout() { }

	private void SetupText(TMP_Text statText, BigNumber statValue, bool isFormat) { }

	private void SetupText(TMP_Text statText, float statValue, bool isFormat) { }

}

