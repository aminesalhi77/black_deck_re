namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class BaseLootPopUp : BaseWindowWithData<BaseLootPopUpData>
{
	[CompilerGenerated]
	private struct <SetupAsync>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public BaseLootPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	private class SetInfo
	{
		public int MinRank; //Field offset: 0x10
		public int MaxRank; //Field offset: 0x14

		public SetInfo() { }

	}

	[Header("General")]
	[SerializeField]
	[Space]
	protected GameItemLabel label; //Field offset: 0x120
	[SerializeField]
	protected GameObject itemPanelState; //Field offset: 0x128
	[SerializeField]
	protected GameObject packagePanelState; //Field offset: 0x130
	[SerializeField]
	protected GameObject cardPanelState; //Field offset: 0x138
	[Header("Package panel")]
	[SerializeField]
	[Space]
	protected TMP_Text description; //Field offset: 0x140
	[SerializeField]
	protected Image shadowImage; //Field offset: 0x148
	[SerializeField]
	protected Image image; //Field offset: 0x150
	[SerializeField]
	protected Transform lootParent; //Field offset: 0x158
	[SerializeField]
	protected EffectScroll scroll; //Field offset: 0x160
	[SerializeField]
	protected ParticleSystem packageParticle; //Field offset: 0x168
	[Header("Item panel")]
	[SerializeField]
	[Space]
	protected GameItem gameItem; //Field offset: 0x170
	[SerializeField]
	protected ParticleSystem itemParticle; //Field offset: 0x178
	[Header("Card panel")]
	[SerializeField]
	[Space]
	protected TMP_Text cardName; //Field offset: 0x180
	[SerializeField]
	protected Image cardImage; //Field offset: 0x188
	[SerializeField]
	protected PanelCardRarity cardRarity; //Field offset: 0x190
	[SerializeField]
	protected RectTransform starsRect; //Field offset: 0x198
	[SerializeField]
	protected ParticleSystem cardParticle; //Field offset: 0x1A0
	protected ILocalization _localization; //Field offset: 0x1A8
	protected IAssets _assets; //Field offset: 0x1B0
	protected IUI _ui; //Field offset: 0x1B8
	protected ILootPackages _lootPackages; //Field offset: 0x1C0
	protected IModuleConfigCards _cards; //Field offset: 0x1C8
	protected IConfigMain _configMain; //Field offset: 0x1D0
	protected CancellationToken _token; //Field offset: 0x1D8
	private IFeatureRewards _featureRewards; //Field offset: 0x1E0
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x1E8
	private IFeaturePackage _featurePackage; //Field offset: 0x1F0
	private readonly List<PackagePossibleLoot> _lootItems; //Field offset: 0x1F8
	[Nullable(2)]
	private CardStarController _cardStarController; //Field offset: 0x200

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	protected BaseLootPopUp() { }

	private void GenerateLoot(ILootPackage lootPackage, string poolTag) { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	private void ResetParticles() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__43))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

	private void SetupCardPanel(IConfigCard card) { }

	private void SetupItemPanel(IDataModelItem lootItem) { }

	private void SetupPackagePanel(ILootPackage lootPackage) { }

	protected void SetupParticles(ParticleSystem particle, MinMaxGradient color) { }

	private void SetupStars(int rarity) { }

	protected void SetupState(IDataModelItem lootItem) { }

	protected void SetupState(ILootPackage lootPackage) { }

	protected void SetupState(IConfigCard card) { }

}

