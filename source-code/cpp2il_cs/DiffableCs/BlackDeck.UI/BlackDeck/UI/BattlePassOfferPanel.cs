namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattlePassOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0xB8
	[SerializeField]
	private DownloadImage seasonImage; //Field offset: 0xC0
	[SerializeField]
	private Image backgroundSolid; //Field offset: 0xC8
	[SerializeField]
	private TMP_Text seasonNameText; //Field offset: 0xD0
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0xD8
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0xE0
	[SerializeField]
	private List<BattlePassOfferItem> loot; //Field offset: 0xE8
	private IFeatureIAP _featureIAP; //Field offset: 0xF0
	private IFeatureTimer _featureTimer; //Field offset: 0xF8
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x100
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x108
	private IEventTime _eventTime; //Field offset: 0x110

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public BattlePassOfferPanel() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	public void OnBuyTap() { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void UpdateTimer() { }

}

