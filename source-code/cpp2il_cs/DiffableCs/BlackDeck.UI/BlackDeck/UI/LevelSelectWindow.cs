namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class LevelSelectWindow : BaseWindowWithData<PreBattleWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__48_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelItem, IDataModelEquipment> <>9__48_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelItem, ResourceType> <>9__51_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__51_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetupDungeonStages>b__51_0(IDataModelItem item) { }

		[NullableContext(0)]
		internal ResourceType <SetupDungeonStages>b__51_1(IDataModelItem item) { }

		[NullableContext(0)]
		internal bool <UpdateCampaign>b__48_0(IDataModelItem item) { }

		[NullableContext(0)]
		internal IDataModelEquipment <UpdateCampaign>b__48_1(IDataModelItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public int index; //Field offset: 0x10
		[Nullable(0)]
		public LevelSelectWindow <>4__this; //Field offset: 0x18

		public <>c__DisplayClass47_0() { }

		internal void <SetupCampaign>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		internal void <UpdateCampaign>b__2(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_1
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18

		public <>c__DisplayClass48_1() { }

		internal void <UpdateCampaign>b__3(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_2
	{
		[Nullable(0)]
		public IDataModelItem resource; //Field offset: 0x10

		public <>c__DisplayClass48_2() { }

		internal void <UpdateCampaign>b__4(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		public int index; //Field offset: 0x10
		[Nullable(0)]
		public LevelSelectWindow <>4__this; //Field offset: 0x18

		public <>c__DisplayClass49_0() { }

		internal void <SetupDungeon>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IDataModelItem> fragmentPackages; //Field offset: 0x10

		public <>c__DisplayClass51_0() { }

		internal void <SetupDungeonStages>b__5(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_1
	{
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x10

		public <>c__DisplayClass51_1() { }

		[NullableContext(0)]
		internal bool <SetupDungeonStages>b__2(IDataModelItem targetItem) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_2
	{
		[Nullable(0)]
		public IDataModelItem resource; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18

		public <>c__DisplayClass51_2() { }

		internal void <SetupDungeonStages>b__3(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_3
	{
		[Nullable(0)]
		public IDataModelItem equipment; //Field offset: 0x10

		public <>c__DisplayClass51_3() { }

		internal void <SetupDungeonStages>b__4(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_4
	{
		[Nullable(0)]
		public IDataModelItem resource; //Field offset: 0x10

		public <>c__DisplayClass51_4() { }

		internal void <SetupDungeonStages>b__6(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IDataModelItem> items; //Field offset: 0x10
		[Nullable(0)]
		public string spriteName; //Field offset: 0x18
		[Nullable(0)]
		public string dungeonId; //Field offset: 0x20

		public <>c__DisplayClass55_0() { }

		internal void <AddDungeonEquipments>b__0(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private struct <ScrollToStage>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public LevelSelectWindow <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IBaseElement pack; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupDungeonsAsync>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LevelSelectWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupDungeonStages>d__51 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LevelSelectWindow <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private <>c__DisplayClass51_0 <>8__1; //Field offset: 0x20
		[Nullable(0)]
		private IConfigDungeonChapter <chapter>5__2; //Field offset: 0x28
		private bool <available>5__3; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private List<IReadOnlyList`1<IDataModelItem>> <unlimitedLoots>5__4; //Field offset: 0x38
		[Nullable(0)]
		private string <dungeonId>5__5; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDataModelItem> <resources>5__6; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, IDataModelItem> <otherEquipments>5__7; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<IDataModelItem> <ring>5__8; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<IDataModelItem> <necklace>5__9; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<IDataModelItem> <banner>5__10; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<IDataModelItem> <others>5__11; //Field offset: 0x70
		private int <i>5__12; //Field offset: 0x78
		private Awaiter <>u__1; //Field offset: 0x7C

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupScrollLater>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public LevelSelectWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string Localization = "Windows.LevelSelect."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private ScrollRect scrollLevels; //Field offset: 0x128
	[Header("Campaign Elements")]
	[SerializeField]
	[Space]
	private GameObject campaignTitlePanel; //Field offset: 0x130
	[SerializeField]
	private GameObject chapterNameObject; //Field offset: 0x138
	[SerializeField]
	private DownloadImage chapterImage; //Field offset: 0x140
	[SerializeField]
	private TMP_Text chapterNumberText; //Field offset: 0x148
	[SerializeField]
	private TMP_Text chapterNameText; //Field offset: 0x150
	[Header("Dungeon Elements")]
	[SerializeField]
	[Space]
	private GameObject dungeonTitlePanel; //Field offset: 0x158
	[SerializeField]
	private DownloadImage dungeonImage; //Field offset: 0x160
	[SerializeField]
	private TMP_Text dungeonNameText; //Field offset: 0x168
	[SerializeField]
	private TMP_Text dungeonDescriptionText; //Field offset: 0x170
	[SerializeField]
	[Space]
	private TMP_Text stagePanelText; //Field offset: 0x178
	[SerializeField]
	[Space]
	private TimerBarUI timerBar; //Field offset: 0x180
	[SerializeField]
	[Space]
	private EffectScroll scrollLoot; //Field offset: 0x188
	[SerializeField]
	[Space]
	private GameObject dungeonShopState; //Field offset: 0x190
	[SerializeField]
	private RectTransform dungeonDescriptionPanelRect; //Field offset: 0x198
	[SerializeField]
	private RectTransform dungeonFactionsDescriptionPanelPosition; //Field offset: 0x1A0
	private readonly Color32 _lootTextColor; //Field offset: 0x1A8
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x1B0
	private IFeatureCampaign _featureCampaign; //Field offset: 0x1B8
	private IFeatureDungeons _featureDungeons; //Field offset: 0x1C0
	private IFeatureRewards _featureRewards; //Field offset: 0x1C8
	private IFeatureTimer _featureTimer; //Field offset: 0x1D0
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x1D8
	private IFeatureOffers _featureOffers; //Field offset: 0x1E0
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1E8
	private GameMode _gameModeType; //Field offset: 0x1F0
	private readonly List<LevelSelectLootBar> _lootBars; //Field offset: 0x1F8
	private readonly List<LevelSelectLoot> _lootType; //Field offset: 0x200
	private readonly List<PoolElement> _stages; //Field offset: 0x208
	private Vector2 _startDungeonDescriptionPanelOffsetMin; //Field offset: 0x210
	private Vector2 _startDungeonDescriptionPanelOffsetMax; //Field offset: 0x218

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LevelSelectWindow() { }

	private void AddDungeonEquipments(LevelSelectLootBar panel, List<IDataModelItem> items, string spriteName, string dungeonId) { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void ClearLootBar() { }

	private void ClearStages() { }

	private void EnterToWindow() { }

	public void ForceUpdate() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public virtual void OnVisible() { }

	private void ResetDelegate() { }

	private void ResetTimer() { }

	protected virtual void ResetWindow() { }

	private void ScrollToLastOpenStage() { }

	[AsyncStateMachine(typeof(<ScrollToStage>d__54))]
	private UniTask ScrollToStage(IBaseElement pack, CancellationToken token) { }

	private void SetTimer(bool state, string text) { }

	private void Setup(GameMode gameModeType) { }

	private void SetupCampaign() { }

	private void SetupDungeon() { }

	[AsyncStateMachine(typeof(<SetupDungeonsAsync>d__50))]
	private UniTask SetupDungeonsAsync(CancellationToken token) { }

	[AsyncStateMachine(typeof(<SetupDungeonStages>d__51))]
	private UniTask SetupDungeonStages() { }

	[AsyncStateMachine(typeof(<SetupScrollLater>d__61))]
	private UniTask SetupScrollLater(CancellationToken token) { }

	private void ShowOffers() { }

	private void UpdateCampaign(int difficult) { }

	private void UpdateDungeon() { }

}

