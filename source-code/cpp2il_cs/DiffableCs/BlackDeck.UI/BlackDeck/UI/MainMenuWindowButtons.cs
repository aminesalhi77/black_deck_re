namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MainMenuWindowButtons : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__137_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__139_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__141_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__144_0; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__145_0; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__146_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__147_0; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__149_0; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__151_0; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__152_0; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__153_0; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__154_0; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__155_0; //Field offset: 0x68

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickCampaign>b__137_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickChallenges>b__153_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickCodexButton>b__147_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickDeckManager>b__149_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickDungeons>b__139_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickEvents>b__155_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickForge>b__144_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickMarket>b__146_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickQuest>b__151_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickShop>b__154_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickSparringPit>b__145_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickTownHall>b__141_0() { }

		[NullableContext(2)]
		internal IBaseWindow <OnMissionsClick>b__152_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass156_0
	{
		public int i; //Field offset: 0x10

		public <>c__DisplayClass156_0() { }

		[NullableContext(0)]
		internal bool <OnClickGods>b__0(IStageCardsConfig c) { }

	}

	private const string CampaignKey = "CampaignBTN"; //Field offset: 0x0
	private const string DungeonsKey = "DungeonsBTN"; //Field offset: 0x0
	private const string GuildsKey = "GuildsBTN"; //Field offset: 0x0
	private const string TownHallKey = "TownHallBTN"; //Field offset: 0x0
	private const string GemMineKey = "GemMineBTN"; //Field offset: 0x0
	private const string ForgeKey = "ForgeBTN"; //Field offset: 0x0
	private const string SparringPitKey = "SparringPitBTN"; //Field offset: 0x0
	private const string MarketKey = "MarketBTN"; //Field offset: 0x0
	private const string CodexKey = "CodexBTN"; //Field offset: 0x0
	private const string ArenaKey = "ArenaBTN"; //Field offset: 0x0
	[SerializeField]
	private RectTransform cache; //Field offset: 0x30
	[SerializeField]
	[Space]
	private Material grayScale; //Field offset: 0x38
	[SerializeField]
	[Space]
	private Color greyColor; //Field offset: 0x40
	[SerializeField]
	private Color whiteColor; //Field offset: 0x50
	[SerializeField]
	[Space]
	private SubscribeButton subscribeButton; //Field offset: 0x60
	[SerializeField]
	private XPBoostMapButton xpBoostButton; //Field offset: 0x68
	[SerializeField]
	[Space]
	private List<Sprite> buttonBackgroundBlue; //Field offset: 0x70
	[SerializeField]
	private List<Sprite> buttonBackgroundYellow; //Field offset: 0x78
	[SerializeField]
	private List<Sprite> buttonBackgroundViolet; //Field offset: 0x80
	[SerializeField]
	private List<Sprite> buttonBackgroundGrey; //Field offset: 0x88
	[SerializeField]
	private List<Sprite> buttonBackgroundOrange; //Field offset: 0x90
	[SerializeField]
	private List<Sprite> buttonBackgroundBurgundy; //Field offset: 0x98
	[SerializeField]
	[Space]
	private RectTransform campaignRect; //Field offset: 0xA0
	[SerializeField]
	private TMP_Text campaignLabel; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private RectTransform arenaRect; //Field offset: 0xB0
	[SerializeField]
	private SpriteAnimation arenaPossibleLoot; //Field offset: 0xB8
	[SerializeField]
	private GameObject arenaAlert; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text arenaLabel; //Field offset: 0xC8
	[SerializeField]
	private TMP_Text arenaLock; //Field offset: 0xD0
	[SerializeField]
	private Image arenaIcon; //Field offset: 0xD8
	[SerializeField]
	private List<Image> arenaBackground; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private RectTransform dungeonsRect; //Field offset: 0xE8
	[SerializeField]
	private SpriteAnimation dungeonsPossibleLoot; //Field offset: 0xF0
	[SerializeField]
	private TMP_Text dungeonsLabel; //Field offset: 0xF8
	[SerializeField]
	private TMP_Text dungeonsLock; //Field offset: 0x100
	[SerializeField]
	private Image dungeonsIcon; //Field offset: 0x108
	[SerializeField]
	private List<Image> dungeonsBackground; //Field offset: 0x110
	[SerializeField]
	[Space]
	private RectTransform guildsRect; //Field offset: 0x118
	[SerializeField]
	private TMP_Text guildsLabel; //Field offset: 0x120
	[SerializeField]
	private TMP_Text guildsLock; //Field offset: 0x128
	[SerializeField]
	private Image guildsIcon; //Field offset: 0x130
	[SerializeField]
	private List<Image> guildsBackground; //Field offset: 0x138
	[SerializeField]
	private ChatMessagePanel guildChatMessagePanel; //Field offset: 0x140
	[SerializeField]
	[Space]
	private RectTransform townHallRect; //Field offset: 0x148
	[SerializeField]
	private TMP_Text townHallLabel; //Field offset: 0x150
	[SerializeField]
	private TMP_Text townHallLock; //Field offset: 0x158
	[SerializeField]
	private Image townHallIcon; //Field offset: 0x160
	[SerializeField]
	private List<Image> townHallBackground; //Field offset: 0x168
	[SerializeField]
	[Space]
	private RectTransform gemMineRect; //Field offset: 0x170
	[SerializeField]
	private TMP_Text gemMineLabel; //Field offset: 0x178
	[SerializeField]
	private TMP_Text gemMineLock; //Field offset: 0x180
	[SerializeField]
	private Image gemMineIcon; //Field offset: 0x188
	[SerializeField]
	private GameObject gemMineCollectState; //Field offset: 0x190
	[SerializeField]
	private TMP_Text gemMineCollectText; //Field offset: 0x198
	[SerializeField]
	private List<Image> gemMineBackground; //Field offset: 0x1A0
	[SerializeField]
	[Space]
	private RectTransform forgeRect; //Field offset: 0x1A8
	[SerializeField]
	private TMP_Text forgeLabel; //Field offset: 0x1B0
	[SerializeField]
	private TMP_Text forgeLock; //Field offset: 0x1B8
	[SerializeField]
	private Image forgeIcon; //Field offset: 0x1C0
	[SerializeField]
	private List<Image> forgeBackground; //Field offset: 0x1C8
	[SerializeField]
	[Space]
	private RectTransform sparringPitRect; //Field offset: 0x1D0
	[SerializeField]
	private TMP_Text sparringPitLabel; //Field offset: 0x1D8
	[SerializeField]
	private TMP_Text sparringPitLock; //Field offset: 0x1E0
	[SerializeField]
	private Image sparringPitIcon; //Field offset: 0x1E8
	[SerializeField]
	private List<Image> sparringPitBackground; //Field offset: 0x1F0
	[SerializeField]
	[Space]
	private RectTransform marketRect; //Field offset: 0x1F8
	[SerializeField]
	private TMP_Text marketLabel; //Field offset: 0x200
	[SerializeField]
	private TMP_Text marketLock; //Field offset: 0x208
	[SerializeField]
	private Image marketIcon; //Field offset: 0x210
	[SerializeField]
	private List<Image> marketBackground; //Field offset: 0x218
	[SerializeField]
	[Space]
	private TMP_Text deckManagerLabel; //Field offset: 0x220
	[SerializeField]
	private TMP_Text summonLabel; //Field offset: 0x228
	[SerializeField]
	private TMP_Text questsLabel; //Field offset: 0x230
	[SerializeField]
	private TMP_Text challengesLabel; //Field offset: 0x238
	[SerializeField]
	private TMP_Text shopLabel; //Field offset: 0x240
	[SerializeField]
	private TMP_Text eventsLabel; //Field offset: 0x248
	[SerializeField]
	[Space]
	private RectTransform questsRect; //Field offset: 0x250
	[SerializeField]
	private GameObject questsAlert; //Field offset: 0x258
	[SerializeField]
	private Image questsIcon; //Field offset: 0x260
	[SerializeField]
	[Space]
	private RectTransform challengesRect; //Field offset: 0x268
	[SerializeField]
	private GameObject challengesAlert; //Field offset: 0x270
	[SerializeField]
	private Image challengesIcon; //Field offset: 0x278
	[SerializeField]
	[Space]
	private RectTransform codexMainRect; //Field offset: 0x280
	[SerializeField]
	private RectTransform codexRect; //Field offset: 0x288
	[SerializeField]
	private GameObject codexAlert; //Field offset: 0x290
	[SerializeField]
	private Image codexIcon; //Field offset: 0x298
	[SerializeField]
	private GameObject codexGemAlert; //Field offset: 0x2A0
	[SerializeField]
	private ScaleAnim codexGemScaleAnim; //Field offset: 0x2A8
	[SerializeField]
	[Space]
	private RectTransform wheelOfFortuneRect; //Field offset: 0x2B0
	[SerializeField]
	private GameObject wheelOfFortuneAlert; //Field offset: 0x2B8
	[SerializeField]
	[Space]
	private RectTransform activityRewardsMainRect; //Field offset: 0x2C0
	[SerializeField]
	[Space]
	private RightMenuPanel rightMenuPanel; //Field offset: 0x2C8
	[SerializeField]
	private SummonLiveOpsAlert summonLiveOpsAlert; //Field offset: 0x2D0
	[SerializeField]
	[Space]
	private RectTransform eventsRect; //Field offset: 0x2D8
	[SerializeField]
	private Image eventsIcon; //Field offset: 0x2E0
	[SerializeField]
	private LiveOpsButton liveOpsButton; //Field offset: 0x2E8
	[SerializeField]
	[Space]
	private RectTransform offwallRect; //Field offset: 0x2F0
	[SerializeField]
	[Space]
	private BattlePassWidget battlePassWidget; //Field offset: 0x2F8
	[SerializeField]
	[Space]
	private GameObject godsTestFightsState; //Field offset: 0x300
	[SerializeField]
	private GameObject testBattleButtonsState; //Field offset: 0x308
	private IFeatureGemMine _featureGemMine; //Field offset: 0x310
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x318
	private IFeatureCodex _featureCodex; //Field offset: 0x320
	private IFeatureGods _featureGods; //Field offset: 0x328
	private IFeatureTimer _featureTimer; //Field offset: 0x330
	private IFeaturePlayer _featurePlayer; //Field offset: 0x338
	private IFeatureGuilds _featureGuilds; //Field offset: 0x340
	private IFeatureGuildChat _featureGuildChat; //Field offset: 0x348
	private IFeatureSummon _featureSummon; //Field offset: 0x350
	private IFeatureRank _featureRank; //Field offset: 0x358
	private int _lastRank; //Field offset: 0x360
	private bool _needToUpdate; //Field offset: 0x364

	public MainMenuWindowButtons() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private IBaseWindow <OnClickSummon>b__150_0() { }

	public void OnClickArena() { }

	public void OnClickCampaign() { }

	public void OnClickChallenges() { }

	public void OnClickCodexButton() { }

	public void OnClickDeckManager() { }

	public void OnClickDungeons() { }

	public void OnClickEvents() { }

	public void OnClickForge() { }

	public void OnClickGemMine() { }

	public void OnClickGods(int index) { }

	public void OnClickGuilds() { }

	public void OnClickMarket() { }

	public void OnClickQuest() { }

	public void OnClickSettingsButton() { }

	public void OnClickShop() { }

	public void OnClickSparringPit() { }

	public void OnClickSummon() { }

	public void OnClickTownHall() { }

	public virtual void OnCreate() { }

	public void OnGemMineCollectTap() { }

	private void OnLiveOpsStatusChanged(string id) { }

	public void OnMissionsClick() { }

	private void OnPlayerIsBannedChanged() { }

	private void OnPlayerRankChangedHandler(int rank) { }

	public virtual void ResetElement() { }

	private void SetState(bool state, Graphic icon, Graphic label, Component lockAt, IReadOnlyList<Image> background = null, IReadOnlyList<Sprite> spritesActive = null, IReadOnlyList<Sprite> spritesDisable = null) { }

	private void SetState(bool state, Image icon, TMP_Text label) { }

	public void Setup() { }

	private void ShowInfo(RectTransform rect, string id, IRankLock lockConfig) { }

	private void UpdateEvents() { }

	private void UpdateGodsAlert() { }

	private void UpdateState() { }

	private void UpdateStateActivityRewards() { }

	private void UpdateStateArena() { }

	private void UpdateStateCodex() { }

	private void UpdateStateDungeons() { }

	private void UpdateStateForge() { }

	private void UpdateStateGemMine() { }

	private void UpdateStateGuilds() { }

	private void UpdateStateMarket() { }

	private void UpdateStateOfferwall() { }

	private void UpdateStateSparringPit() { }

	private void UpdateStateTownHall() { }

	private void UpdateStateUpdateChallenges() { }

	private void UpdateStateUpdateQuests() { }

}

