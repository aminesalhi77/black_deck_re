namespace BlackDeck.Features;

public sealed class MailWindowDeepLinkHandler : IDeepLinkHandler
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
		public MailWindowDeepLinkHandler <>4__this; //Field offset: 0x10
		public string letterId; //Field offset: 0x18
		public Func<IDataModelLetter, Boolean> <>9__3; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		[NullableContext(2)]
		internal IBaseWindow <Handle>b__0() { }

		internal bool <Handle>b__3(IDataModelLetter l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public MailWindow window; //Field offset: 0x10

		public <>c__DisplayClass2_1() { }

		[NullableContext(1)]
		internal bool <Handle>b__2(IBaseWindow w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_2
	{
		public MailWindow window; //Field offset: 0x10

		public <>c__DisplayClass2_2() { }

		[NullableContext(1)]
		internal bool <Handle>b__4(IBaseWindow w) { }

	}

	[Nullable(1)]
	private IFeatureMail _featureMail; //Field offset: 0x10

	public MailWindowDeepLinkHandler() { }

	[NullableContext(1)]
	public override void Handle(IReadOnlyDictionary<String, String> parameters) { }

	public override void Initialize() { }

}

