namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureFoil : FeatureBase, IFeatureFoil, IFeature
{
	[CompilerGenerated]
	private struct <ResetFoil>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard dataDeckCard; //Field offset: 0x18
		public SourceData source; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestResetCardFoil> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpgradeFoil>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard dataDeckCard; //Field offset: 0x18
		public int totalPrice; //Field offset: 0x20
		public int nextFoilLevel; //Field offset: 0x24
		public bool isMaxUpgrade; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestUpgradeCardFoil> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public FeatureFoil() { }

	private bool CheckFoilPrice(IDeckCard deckCard) { }

	public override int GetFoilPrice(IDeckCard deckCard) { }

	[NullableContext(0)]
	public override ValueTuple<Int32, Int32> GetPossibleFoilUpgrades(IDeckCard deckCard, bool isMaxLevelUpgrade) { }

	public override bool IsCardSupportFoil(IDeckCard card) { }

	public override bool IsUpgradeNotification(IDeckCard deckCard) { }

	public override void OpenFoilCardWindow(IDeckCard deckCard) { }

	[AsyncStateMachine(typeof(<ResetFoil>d__3))]
	public override UniTask ResetFoil(IDeckCard dataDeckCard, SourceData source, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UpgradeFoil>d__2))]
	public override UniTask UpgradeFoil(IDeckCard dataDeckCard, int totalPrice, int nextFoilLevel, bool isMaxUpgrade, CancellationToken token) { }

}

