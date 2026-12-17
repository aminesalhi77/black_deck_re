namespace BlackDeck.Features;

public class FeatureCardClasses : FeatureBase, IFeatureCardClasses, IFeature
{
	[CompilerGenerated]
	private struct <RequestCardClassUpgrade>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SourceData source; //Field offset: 0x18
		public CardClassType cardClass; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private Awaiter<CardClassUpgradeRequest> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x10

	public FeatureCardClasses() { }

	public override int GetAlertsCount() { }

	[NullableContext(1)]
	public override string GetLocalizedCardClass(CardClassType cardClass) { }

	public override bool IsCanBuyUpgrade(int level) { }

	public virtual void OnInitialized() { }

	[AsyncStateMachine(typeof(<RequestCardClassUpgrade>d__4))]
	public override UniTask RequestCardClassUpgrade(SourceData source, CardClassType cardClass, CancellationToken token) { }

}

