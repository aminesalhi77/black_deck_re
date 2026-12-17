namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class CardSkinInfoPopUp : BaseWindowWithData<CardSkinInfoPopUpData>, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <UpgradeCardSkinAsync>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardSkinInfoPopUp <>4__this; //Field offset: 0x18
		public bool isAltUpgrade; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x128
	[SerializeField]
	private DownloadImage defaultSkinImage; //Field offset: 0x130
	[SerializeField]
	private CardSkinNamePanel namePanel; //Field offset: 0x138
	[SerializeField]
	[Space]
	private CardSkinBigItem cardSkinItem; //Field offset: 0x140
	[SerializeField]
	[Space]
	private CardSkinParamPanel levelParamPanel; //Field offset: 0x148
	[SerializeField]
	private CardSkinParamPanel firstStatParamPanel; //Field offset: 0x150
	[SerializeField]
	private CardSkinParamPanel secondStatParamPanel; //Field offset: 0x158
	[SerializeField]
	[Space]
	private GameObject actionPanelState; //Field offset: 0x160
	[SerializeField]
	private GameObject infoPanelState; //Field offset: 0x168
	[SerializeField]
	[Space]
	private CanvasGroup upgradeButtonCanvasGroup; //Field offset: 0x170
	[SerializeField]
	private CanvasGroup altUpgradeButtonCanvasGroup; //Field offset: 0x178
	[SerializeField]
	private LayoutElement upgradeButtonLayoutElement; //Field offset: 0x180
	[SerializeField]
	private LayoutElement altUpgradeButtonLayoutElement; //Field offset: 0x188
	[SerializeField]
	[Space]
	private GameObject resetButtonState; //Field offset: 0x190
	[SerializeField]
	private GameObject assignButtonState; //Field offset: 0x198
	[SerializeField]
	private GameObject maxButtonState; //Field offset: 0x1A0
	[SerializeField]
	[Space]
	private TMP_Text upgradePriceText; //Field offset: 0x1A8
	[SerializeField]
	private TMP_Text altUpgradePriceText; //Field offset: 0x1B0
	[SerializeField]
	private TMP_Text ownedSkinsText; //Field offset: 0x1B8
	[Header("FX")]
	[SerializeField]
	private UpgradeLabelPanel[] labelEffectPanels; //Field offset: 0x1C0
	[SerializeField]
	private ParticlePlay upgradeParticle; //Field offset: 0x1C8
	private ISound _sound; //Field offset: 0x1D0
	private ILocalization _localization; //Field offset: 0x1D8
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x1E0
	private UniTask _cardSkinTask; //Field offset: 0x1E8
	[Nullable(0)]
	private UniTask<Boolean> _upgradeTask; //Field offset: 0x1F8

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardSkinInfoPopUp() { }

	public void AltUpgradeSkinPressed() { }

	public void AltUpgradeSkinTap() { }

	public void AssignSkinTap() { }

	private void DisableButtonStates() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	private void OnCardSkinChanged() { }

	public virtual void OnCreate() { }

	public void OnDefaultSkinTap() { }

	public void OnInfoSkinTap() { }

	protected virtual void OnOpen() { }

	private void PlayFx() { }

	private void PlaySfx() { }

	private void RefreshInfo() { }

	public void ResetSkinTap() { }

	protected virtual void ResetWindow() { }

	private void SetUpgradeButtonsLayoutState(bool isIgnore) { }

	private void SetupInfoState() { }

	private void SetupInitialSkinStats(IConfigCardSkin cardSkin) { }

	private void SetupLevelParamPanel() { }

	private void SetupParamPanels() { }

	private void SetupSkinState() { }

	private void SetupStatParamPanel(CardSkinParamPanel paramPanel, AbilityStatsType statType) { }

	private void SetupStatValueParamPanel(CardSkinParamPanel paramPanel, AbilityStatsType statType, float value) { }

	private void SetupUpgradeStatValueParamPanel(CardSkinParamPanel paramPanel, AbilityStatsType statType, float currentValue, float nextValue) { }

	[AsyncStateMachine(typeof(<UpgradeCardSkinAsync>d__43))]
	private UniTask UpgradeCardSkinAsync(bool isAltUpgrade, CancellationToken token) { }

	public void UpgradeSkinPressed() { }

	public void UpgradeSkinTap() { }

}

