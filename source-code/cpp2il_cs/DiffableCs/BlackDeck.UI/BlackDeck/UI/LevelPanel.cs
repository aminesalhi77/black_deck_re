namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LevelPanel : BaseElement
{
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text progressText; //Field offset: 0x38
	[SerializeField]
	private CanvasGroup sliderState; //Field offset: 0x40
	[SerializeField]
	private CanvasGroup normalState; //Field offset: 0x48
	[SerializeField]
	private CanvasGroup maxLevelState; //Field offset: 0x50
	[SerializeField]
	private DefaultButton sliderButton; //Field offset: 0x58
	[SerializeField]
	private Slider slider; //Field offset: 0x60
	private IFeatureCardLevelUp _featureCardLevelUp; //Field offset: 0x68
	private bool _isShowProgress; //Field offset: 0x70

	public LevelPanel() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard cardData, bool isShowProgress) { }

	private void ShowInfo() { }

	public void ShowLevelInfo() { }

	public void ShowSliderInfo() { }

}

