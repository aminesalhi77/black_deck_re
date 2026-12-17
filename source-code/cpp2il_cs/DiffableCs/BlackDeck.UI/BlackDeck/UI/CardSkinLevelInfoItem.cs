namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinLevelInfoItem : PoolElement
{
	private const string GreenColorHex = "#5FFF00"; //Field offset: 0x0
	private const string GrayColorHex = "#9D9D9D"; //Field offset: 0x0
	private const string LevelFormat = "<color={0}>+{1}"; //Field offset: 0x0
	private const string StatFormat = "{0} +{1}"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text levelText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text firstStatText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text secondStatText; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GameObject highlightPanel; //Field offset: 0x68
	[SerializeField]
	[Space]
	private Image lockStateImage; //Field offset: 0x70
	[SerializeField]
	private Image topLineImage; //Field offset: 0x78
	private ILocalization _localization; //Field offset: 0x80
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x88

	public CardSkinLevelInfoItem() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(CardSkinLevelInfoDynamicController controller) { }

	private void SetupStatText(TMP_Text statText, AbilityStatsType statType, float statValue) { }

}

