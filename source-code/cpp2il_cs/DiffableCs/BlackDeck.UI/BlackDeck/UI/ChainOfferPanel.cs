namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ChainOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0xB8
	[SerializeField]
	private OfferPanel offerPanel; //Field offset: 0xC0
	[SerializeField]
	private GameObject timerState; //Field offset: 0xC8
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0xD0
	[SerializeField]
	private Transform progressButtonsRoot; //Field offset: 0xD8
	private readonly List<IDataOfferActive> _offers; //Field offset: 0xE0
	private readonly List<ProgressButton> _progressButtons; //Field offset: 0xE8
	private IEventTime _eventTime; //Field offset: 0xF0
	private int _activeIndex; //Field offset: 0xF8
	private IFeatureTimer _featureTimer; //Field offset: 0x100

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public ChainOfferPanel() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	private void OnProgressButtonTap(ProgressButton progressButton) { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	private void SelectOfferIndex(int index) { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void UpdateTimer() { }

}

