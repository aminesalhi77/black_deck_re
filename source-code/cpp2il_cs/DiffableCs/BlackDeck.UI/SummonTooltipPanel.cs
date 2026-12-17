//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SummonTooltipPanel : BaseElement
{
	private const string FeaturedCardLocalizationKey = "Windows.Summon.FeaturedCard"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text _prefix; //Field offset: 0x30
	[SerializeField]
	private TMP_Text _suffix; //Field offset: 0x38
	[SerializeField]
	private TMP_Text _featureCardText; //Field offset: 0x40
	[SerializeField]
	private RectTransform _featureCardContainer; //Field offset: 0x48

	public SummonTooltipPanel() { }

	public void Setup(string localizationText) { }

}

