namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureMainMenu : FeatureBase, IFeatureMainMenu, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public FeatureMainMenu <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18

		public <>c__DisplayClass16_0() { }

		internal void <WaitForMiniGame>g__CompleteHandler|0(bool isVictory) { }

	}

	[CompilerGenerated]
	private struct <OpenMainMenuWindow>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureMainMenu <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private bool <completeBattleTutorial>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowPopups>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureMainMenu <>4__this; //Field offset: 0x18
		public bool full; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForMiniGame>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureMainMenu <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private static readonly ILogger Logger; //Field offset: 0x0
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x10
	private IFeatureTutorial _featureTutorial; //Field offset: 0x18
	private IFeatureMiniGames _featureMiniGames; //Field offset: 0x20
	private IFeatureMail _featureMail; //Field offset: 0x28
	private IFeatureOffers _featureOffers; //Field offset: 0x30
	private IFeaturePlayer _featurePlayer; //Field offset: 0x38
	private IFeatureOfferwall _featureOfferwall; //Field offset: 0x40
	private IFeatureIAP _featureIap; //Field offset: 0x48
	private bool _isFirstCheckCompleted; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsFirstOpenMainMenu>k__BackingField; //Field offset: 0x51

	public override bool IsFirstOpenMainMenu
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	private static FeatureMainMenu() { }

	public FeatureMainMenu() { }

	[CompilerGenerated]
	private void <OpenMainMenuWindow>b__15_0() { }

	private void AfterOpenMainMenuWindow(bool full) { }

	public override void ExitToMainMenu() { }

	[CompilerGenerated]
	public override bool get_IsFirstOpenMainMenu() { }

	public virtual void OnInitialized() { }

	[AsyncStateMachine(typeof(<OpenMainMenuWindow>d__15))]
	public override UniTask OpenMainMenuWindow(CancellationToken token) { }

	[CompilerGenerated]
	public override void set_IsFirstOpenMainMenu(bool value) { }

	[AsyncStateMachine(typeof(<ShowPopups>d__18))]
	private UniTask ShowPopups(bool full) { }

	public override IFeatureTutorialStage TryStartTutorial(bool trigger = true) { }

	[AsyncStateMachine(typeof(<WaitForMiniGame>d__16))]
	private UniTask WaitForMiniGame(CancellationToken token) { }

}

