namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonCardUI : SummonCardBaseUI
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public bool isLight; //Field offset: 0x10
		[Nullable(0)]
		public SummonCardUI <>4__this; //Field offset: 0x18

		public <>c__DisplayClass30_0() { }

		internal void <ShowBySummoningGate>g__Action|0() { }

	}

	[Nullable(2)]
	[SerializeField]
	[Space]
	private AttackTypeIcon attackTypeIcon; //Field offset: 0xE0
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private CanvasGroup mainCanvasGroup; //Field offset: 0xF0
	[SerializeField]
	[Space]
	private CanvasGroup cardLight; //Field offset: 0xF8
	[SerializeField]
	private CanvasGroup cardLightGold; //Field offset: 0x100
	[SerializeField]
	private CanvasGroup cardLightFoil; //Field offset: 0x108
	[SerializeField]
	private CanvasGroup cardLightUncommon; //Field offset: 0x110
	[SerializeField]
	private CanvasGroup cardLightRare; //Field offset: 0x118
	[SerializeField]
	private CanvasGroup cardLightEpic; //Field offset: 0x120
	[SerializeField]
	private CanvasGroup cardLightLegendary; //Field offset: 0x128
	[Nullable(2)]
	[SerializeField]
	[Space]
	private GameObject abilitiesIconBar; //Field offset: 0x130
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[SerializeField]
	private List<DownloadImage> abilitiesIcons; //Field offset: 0x138
	[SerializeField]
	protected DownloadImage patternIcon; //Field offset: 0x140
	[SerializeField]
	private TMP_Text strengthText; //Field offset: 0x148
	[SerializeField]
	protected SummonCardInfoPanel summonCardInfoPanel; //Field offset: 0x150
	private IConfigCard _cardConfig; //Field offset: 0x158
	private IDeckCard _deckCard; //Field offset: 0x160
	private int _id; //Field offset: 0x168
	private SummonSnapScroll _scroll; //Field offset: 0x170
	private bool _isLevelCapPreview; //Field offset: 0x178
	private Tween _gateTween; //Field offset: 0x180

	public SummonCardUI() { }

	[CompilerGenerated]
	private void <HideBySummoningGate>b__31_0() { }

	public void GoToObject() { }

	public virtual void HideBySummoningGate(bool fast = false) { }

	public void OnInfoButtonClick() { }

	protected virtual bool RarityFrameVisible() { }

	public virtual void ResetElement() { }

	private void ResetLight() { }

	public virtual void SetActive(bool fast = false) { }

	public virtual void SetInactive(bool fast = false) { }

	public void SetSummonLight() { }

	public virtual void Setup(ISummonItem summonItem, int id = -1, SummonSnapScroll scroll = null, bool isFoil = false, bool isLevelCapped = true, bool showUpgrade = false, bool showName = true, bool simpleIcon = false, bool isRarityLabel = false) { }

	public void Setup(IConfigCard cardConfig, int id = -1, SummonSnapScroll scroll = null, bool isLevelCapped = true, bool isRarityLabel = false) { }

	private void SetupAbilitiesIcons(IReadOnlyList<IConfigAbilityBase> abilities) { }

	protected override void SetupAttackPattern(IDeckCard deckCard) { }

	private void SetupDeckCard(IDeckCard deckCard, bool isRarityLabel) { }

	protected override void SetupStars(int rarity) { }

	public virtual void ShowBySummoningGate(bool isLight = true) { }

	public void ShowBySummoningResult() { }

	private void StopGateTween() { }

}

