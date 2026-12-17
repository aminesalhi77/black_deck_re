namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TraitifyWindow : BaseWindowWithData<TraitifyWindowData>, ITopPanelWindow
{
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	private CardClassBackground background; //Field offset: 0x128
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x130
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x138
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x140
	[SerializeField]
	private StarsPanel starsPanel; //Field offset: 0x148
	[SerializeField]
	private TraitUpgrade traitUpgrade; //Field offset: 0x150
	[SerializeField]
	[Space]
	private UpgradeParamPanel strengthParamPanel; //Field offset: 0x158
	[SerializeField]
	private UpgradeParamPanel antiCritChanceParamPanel; //Field offset: 0x160
	[SerializeField]
	private UpgradeParamPanel antiCritDamageParamPanel; //Field offset: 0x168
	[SerializeField]
	[Space]
	private GameObject maxTextState; //Field offset: 0x170
	[SerializeField]
	private GameObject buttonNormalState; //Field offset: 0x178
	[SerializeField]
	private GameObject buttonMaxState; //Field offset: 0x180
	[SerializeField]
	private GameObject labelState; //Field offset: 0x188
	[SerializeField]
	private TMP_Text maxText; //Field offset: 0x190
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x198
	[SerializeField]
	private TMP_Text resourceBonusText; //Field offset: 0x1A0
	[SerializeField]
	private SkillUpgradePanel skillUpgradePanel; //Field offset: 0x1A8
	[SerializeField]
	private SwapStateButton button; //Field offset: 0x1B0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1B8
	private IFeatureCardTraits _featureCardTraits; //Field offset: 0x1C0
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1C8
	private bool _isMaxState; //Field offset: 0x1D0
	private int _maxLevel; //Field offset: 0x1D4
	private IDeckCard _upgradedCard; //Field offset: 0x1D8
	private SkillSlot _skillUpgradeSlot; //Field offset: 0x1E0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TraitifyWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnInfoTap() { }

	protected virtual void OnOpen() { }

	public void OnTraitifyTap() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void SetupAbility(AbilitySlot slot) { }

	private void SetupParamPanel(BigNumber oldStat, BigNumber newStat, UpgradeParamPanel upgradeParamPanel, string format = "{0}") { }

	private void UpdateInfo() { }

}

