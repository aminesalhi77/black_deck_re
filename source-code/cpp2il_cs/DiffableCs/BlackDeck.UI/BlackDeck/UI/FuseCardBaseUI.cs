namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FuseCardBaseUI : SummonCardBaseUI
{
	[SerializeField]
	[Space]
	private PanelCardRarity panelCardRarity; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private StarsPanel stars; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private CanvasGroup cardLightGold; //Field offset: 0xF0
	[SerializeField]
	[Space]
	private GameObject timerBar; //Field offset: 0xF8
	[SerializeField]
	private TextMeshProUGUI timerText; //Field offset: 0x100
	private IConfigFuseCard _fuseConfig; //Field offset: 0x108
	private IConfigCard _cardConfig; //Field offset: 0x110
	private int _id; //Field offset: 0x118
	private SummonSnapScroll _scroll; //Field offset: 0x120
	private CardStarController _cardStarController; //Field offset: 0x128
	private bool _state; //Field offset: 0x130
	private bool _isTimeLimited; //Field offset: 0x131
	private IFeatureTimer _featureTimer; //Field offset: 0x138
	private IFeatureFuse _featureFuse; //Field offset: 0x140

	public IConfigCard Config
	{
		 get { } //Length: 8
	}

	public FuseCardBaseUI() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <Setup>b__18_0(IConfigFuseCard f) { }

	public IConfigCard get_Config() { }

	public void OnCardClick() { }

	protected virtual bool RarityFrameVisible() { }

	public virtual void ResetElement() { }

	public virtual void SetActive(bool fast = false) { }

	public virtual void SetInactive(bool fast = false) { }

	public virtual void Setup(ISummonItem summonItem, int id = -1, SummonSnapScroll scroll = null, bool isFoil = false, bool isLevelCapped = true, bool showUpgrade = false, bool showName = true, bool simpleIcon = false, bool isRarityLabel = false) { }

	private void Setup(IConfigCard cardConfig, int id = -1, SummonSnapScroll scroll = null) { }

	private void TimerUpdatedHandler() { }

}

