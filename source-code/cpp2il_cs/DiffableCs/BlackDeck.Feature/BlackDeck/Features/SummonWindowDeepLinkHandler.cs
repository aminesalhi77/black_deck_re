namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class SummonWindowDeepLinkHandler : IDeepLinkHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public SummonWindowDeepLinkHandler <>4__this; //Field offset: 0x10
		public int tabIndex; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		[NullableContext(2)]
		internal IBaseWindow <Handle>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_1
	{
		[Nullable(0)]
		public IBaseWindow window; //Field offset: 0x10

		public <>c__DisplayClass3_1() { }

		internal bool <Handle>b__1(IBaseWindow w) { }

	}

	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x10
	private IFeatureSummon _featureSummon; //Field offset: 0x18

	public SummonWindowDeepLinkHandler() { }

	public override void Handle(IReadOnlyDictionary<String, String> parameters) { }

	public override void Initialize() { }

}

