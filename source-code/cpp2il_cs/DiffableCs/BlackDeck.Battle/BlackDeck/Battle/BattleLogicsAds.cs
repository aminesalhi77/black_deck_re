namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleLogicsAds
{
	[CompilerGenerated]
	private struct <AdResurrect>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogicsAds <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x20
		[Nullable(0)]
		public IBattleCard card; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateAdResurrectCard>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public BattleTeamType battleTeamType; //Field offset: 0x18
		[Nullable(0)]
		public BattleLogicsAds <>4__this; //Field offset: 0x20
		private float <delay>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x2C

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly BattleLogics _controller; //Field offset: 0x10
	private int _turnNumberAdWasShown; //Field offset: 0x18
	private bool _isAdCardVidible; //Field offset: 0x1C

	private IFeatureAdRewards FeatureAdRewards
	{
		private get { } //Length: 28
	}

	private IFeatureApplication FeatureApplication
	{
		private get { } //Length: 28
	}

	private IBattleLogicsFields Fields
	{
		private get { } //Length: 28
	}

	public BattleLogicsAds(BattleLogics controller) { }

	[AsyncStateMachine(typeof(<AdResurrect>d__10))]
	public UniTask AdResurrect(IBattleCard card, RectTransform rectTransform) { }

	private IFeatureAdRewards get_FeatureAdRewards() { }

	private IFeatureApplication get_FeatureApplication() { }

	private IBattleLogicsFields get_Fields() { }

	private BigNumber GetCardPower(IEnumerable<IBattleCard> cards) { }

	public void HideAdResurrectCard() { }

	private bool TryPlaceAdResurrectCard(float delay) { }

	[AsyncStateMachine(typeof(<UpdateAdResurrectCard>d__11))]
	public UniTask UpdateAdResurrectCard(BattleTeamType battleTeamType) { }

}

