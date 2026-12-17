namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class ArenaPreBattleWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <StartBattle>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaPreBattleWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int CostValue = 1; //Field offset: 0x0
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private ArenaEnemyPreBattleElement enemyPreBattleElement; //Field offset: 0x120
	[SerializeField]
	private DecksPreBattlePanel enemyDecks; //Field offset: 0x128
	[SerializeField]
	private DecksPreBattlePanel myDecks; //Field offset: 0x130
	[SerializeField]
	private TMP_Text battleText; //Field offset: 0x138
	[SerializeField]
	[Space]
	private TMP_Text nameEnemy; //Field offset: 0x140
	private IFeatureResources _featureResources; //Field offset: 0x148
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x150
	private IFeatureTutorial _featureTutorial; //Field offset: 0x158
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x160
	private IFeatureDecks _featureDecks; //Field offset: 0x168
	private IFeatureArena _featureArena; //Field offset: 0x170
	private IFeatureAdInterstitial _featureAdInterstitial; //Field offset: 0x178
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x180
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x188
	private bool _started; //Field offset: 0x190
	private bool _waitAdInterstitial; //Field offset: 0x191

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ArenaPreBattleWindow() { }

	[CompilerGenerated]
	private bool <StartBattle>b__33_1() { }

	[CompilerGenerated]
	private IBaseWindow <StartBattle>g__OnShow|33_0() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnAfterInterstitial() { }

	private void OnAutoEquipDeckHandler(string changedDeckId) { }

	public void OnBattleTap() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	public void Setup(IDataModelArenaPlayer enemyPlayer) { }

	[AsyncStateMachine(typeof(<StartBattle>d__33))]
	private UniTaskVoid StartBattle(CancellationToken token) { }

	private void UpdateButtons() { }

}

