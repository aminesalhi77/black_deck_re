namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class FoilCardWindow : BaseWindowWithData<FoilWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <UpgradeFoilAsync>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FoilCardWindow <>4__this; //Field offset: 0x18
		public int totalPrice; //Field offset: 0x20
		public int nextFoilLevel; //Field offset: 0x24
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string LEVEL_FORMAT = "+{0}"; //Field offset: 0x0
	private const string UPGRADE_PRICE_FORMAT = "<sprite name={0}> {1}"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private DownloadImage cardImage; //Field offset: 0x128
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x130
	[SerializeField]
	private GameObject foilPanel; //Field offset: 0x138
	[SerializeField]
	private TMP_Text foilLevelText; //Field offset: 0x140
	[SerializeField]
	[Space]
	private CardLevelParamPanel levelParamPanel; //Field offset: 0x148
	[SerializeField]
	private CardLevelParamPanel strengthParamPanel; //Field offset: 0x150
	[SerializeField]
	private CardLevelParamPanel criticalChanceParamPanel; //Field offset: 0x158
	[SerializeField]
	private CardLevelParamPanel criticalDamageParamPanel; //Field offset: 0x160
	[SerializeField]
	[Space]
	private TMP_Text maxLevelText; //Field offset: 0x168
	[SerializeField]
	[Space]
	private SwapStateButton upgradeFoilButton; //Field offset: 0x170
	[SerializeField]
	private TMP_Text upgradePriceText; //Field offset: 0x178
	[SerializeField]
	[Space]
	private GameObject maxUpgradeButtonState; //Field offset: 0x180
	[SerializeField]
	private Toggle maxUpgradeToggle; //Field offset: 0x188
	[SerializeField]
	[Space]
	private SwapStateButton resetFoilButton; //Field offset: 0x190
	[Header("FX")]
	[SerializeField]
	private UpgradeLabelPanel[] labelEffectPanels; //Field offset: 0x198
	[SerializeField]
	private ParticlePlay upgradeParticle; //Field offset: 0x1A0
	[SerializeField]
	[Space]
	private float foilTextBounceDuration; //Field offset: 0x1A8
	private IFeatureFoil _featureFoil; //Field offset: 0x1B0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1B8
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1C0
	private IDeckCard _currentCard; //Field offset: 0x1C8
	private IDeckCard _newCard; //Field offset: 0x1D0
	private UniTask _upgradeTask; //Field offset: 0x1D8
	private bool _isMaxLevelUpgrade; //Field offset: 0x1E8
	private Tween _foilLevelTextAnimation; //Field offset: 0x1F0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public FoilCardWindow() { }

	private void EventCardFoilResetHandler(IEventBase eventBase) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public void MaxUpgradeFoilTap() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public virtual void OnVisible() { }

	public void OpenCardFoilInfo() { }

	public void OpenResetCardFoilPopUp() { }

	private void RefreshWindow() { }

	protected virtual void ResetWindow() { }

	private void SetupParamPanel(float currentStat, float nextStat, CardLevelParamPanel paramPanel) { }

	private void TriggerOpen() { }

	private void UpgradeAnimation() { }

	public void UpgradeCardFoilPressed() { }

	public void UpgradeCardFoilTap() { }

	private void UpgradeFoil(int totalPrice, int nextFoilLevel) { }

	[AsyncStateMachine(typeof(<UpgradeFoilAsync>d__44))]
	private UniTask UpgradeFoilAsync(int totalPrice, int nextFoilLevel, CancellationToken token) { }

}

