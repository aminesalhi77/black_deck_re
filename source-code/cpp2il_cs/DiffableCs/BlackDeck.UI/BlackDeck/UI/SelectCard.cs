namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SelectCard : PoolElement
{
	public static Action<SelectCard> OnSelected; //Field offset: 0x0
	[SerializeField]
	private CardUI card; //Field offset: 0x50
	[SerializeField]
	private ExpProgressPanel cardProgressSlider; //Field offset: 0x58
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x60
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x68
	private IDeckCard _deckCard; //Field offset: 0x70
	private bool _isMaxLevelState; //Field offset: 0x78
	[CompilerGenerated]
	private bool <IsUseMaxState>k__BackingField; //Field offset: 0x79

	public IDeckCard DeckCard
	{
		 get { } //Length: 8
	}

	public CardDisabledState DisabledState
	{
		 get { } //Length: 28
	}

	public bool IsSelectedState
	{
		 get { } //Length: 28
	}

	public private bool IsUseMaxState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public SelectCard() { }

	public void ChangeSelectState() { }

	public void DisableSelectedState() { }

	public IDeckCard get_DeckCard() { }

	public CardDisabledState get_DisabledState() { }

	public bool get_IsSelectedState() { }

	[CompilerGenerated]
	public bool get_IsUseMaxState() { }

	public virtual void OnCreate() { }

	public void OnSelectTap() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_IsUseMaxState(bool value) { }

	public void SetDisabledState(CardDisabledState state) { }

	private void SetMaxLevelState(bool isMaxLevelState) { }

	public void SetSelectedState(bool isSelectedState) { }

	public void Setup(IDeckCard deckCard, bool isCollection = true, bool isUseMaxState = true, bool isUseSlider = true) { }

	public void ShowCardInfo() { }

}

