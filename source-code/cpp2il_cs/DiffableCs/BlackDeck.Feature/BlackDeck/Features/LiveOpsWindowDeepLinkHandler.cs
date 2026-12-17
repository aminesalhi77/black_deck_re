namespace BlackDeck.Features;

public class LiveOpsWindowDeepLinkHandler : IDeepLinkHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__2_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <Handle>b__2_1() { }

	}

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
		public LiveOpsInfoWindow window; //Field offset: 0x10

		public <>c__DisplayClass2_1() { }

		[NullableContext(1)]
		internal bool <Handle>b__2(IBaseWindow w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_2
	{
		public LiveOpsWindow window; //Field offset: 0x10

		public <>c__DisplayClass2_2() { }

		[NullableContext(1)]
		internal bool <Handle>b__3(IBaseWindow w) { }

	}

	[Nullable(1)]
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x10

	public LiveOpsWindowDeepLinkHandler() { }

	[NullableContext(1)]
	public override void Handle(IReadOnlyDictionary<String, String> parameters) { }

	public override void Initialize() { }

}

