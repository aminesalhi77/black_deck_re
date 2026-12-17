namespace BlackDeck.Features;

public sealed class BattlePassWindowDeepLinkHandler : IDeepLinkHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public string eventId; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		[NullableContext(2)]
		internal IBaseWindow <Handle>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public BattlePassWindow window; //Field offset: 0x10

		public <>c__DisplayClass2_1() { }

		[NullableContext(1)]
		internal bool <Handle>b__1(IBaseWindow w) { }

	}

	[Nullable(1)]
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x10

	public BattlePassWindowDeepLinkHandler() { }

	[NullableContext(1)]
	public override void Handle(IReadOnlyDictionary<String, String> parameters) { }

	public override void Initialize() { }

}

