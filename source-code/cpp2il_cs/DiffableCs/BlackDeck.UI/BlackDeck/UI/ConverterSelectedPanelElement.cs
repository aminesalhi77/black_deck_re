namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ConverterSelectedPanelElement : SelectedPanelElement
{
	[SerializeField]
	private TMP_Text converterText; //Field offset: 0x58
	[SerializeField]
	private DownloadImage converterImage; //Field offset: 0x60
	[SerializeField]
	private RectTransform layoutGroupTransform; //Field offset: 0x68
	private IFeatureCardConverter _featureCardConverter; //Field offset: 0x70

	public ConverterSelectedPanelElement() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public virtual void Setup(ICardBase card) { }

}

