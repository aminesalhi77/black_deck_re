namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class NoOpTransaction : NoOpSpan, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan
{
	[CompilerGenerated]
	private static readonly ITransactionTracer <Instance>k__BackingField; //Field offset: 0x0

	public override IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 88
	}

	public override SentryContexts Contexts
	{
		 get { } //Length: 84
	}

	[Nullable(2)]
	public override string Distribution
	{
		[NullableContext(2)]
		 get { } //Length: 72
		[NullableContext(2)]
		 set { } //Length: 4
	}

	[Nullable(2)]
	public override string Environment
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 4
	}

	public override IReadOnlyList<String> Fingerprint
	{
		 get { } //Length: 88
		 set { } //Length: 4
	}

	public static ITransactionTracer Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public override Nullable<SentryLevel> Level
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public override string Name
	{
		 get { } //Length: 72
		 set { } //Length: 4
	}

	public override TransactionNameSource NameSource
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override string Platform
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override string Release
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 4
	}

	public override SentryRequest Request
	{
		 get { } //Length: 84
	}

	public override SdkVersion Sdk
	{
		 get { } //Length: 80
	}

	public override IReadOnlyCollection<ISpan> Spans
	{
		 get { } //Length: 88
	}

	[Nullable(2)]
	public override string TransactionName
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 4
	}

	public override SentryUser User
	{
		 get { } //Length: 84
	}

	private static NoOpTransaction() { }

	private NoOpTransaction() { }

	public override void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public override IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public override SentryContexts get_Contexts() { }

	[NullableContext(2)]
	public override string get_Distribution() { }

	[NullableContext(2)]
	public override string get_Environment() { }

	public override IReadOnlyList<String> get_Fingerprint() { }

	[CompilerGenerated]
	public static ITransactionTracer get_Instance() { }

	public override Nullable<SentryLevel> get_Level() { }

	public override string get_Name() { }

	public override TransactionNameSource get_NameSource() { }

	[NullableContext(2)]
	public override string get_Platform() { }

	[NullableContext(2)]
	public override string get_Release() { }

	public override SentryRequest get_Request() { }

	public override SdkVersion get_Sdk() { }

	public override IReadOnlyCollection<ISpan> get_Spans() { }

	[NullableContext(2)]
	public override string get_TransactionName() { }

	public override SentryUser get_User() { }

	[NullableContext(2)]
	public override ISpan GetLastActiveSpan() { }

	[NullableContext(2)]
	public override void set_Distribution(string value) { }

	[NullableContext(2)]
	public override void set_Environment(string value) { }

	public override void set_Fingerprint(IReadOnlyList<String> value) { }

	public override void set_Level(Nullable<SentryLevel> value) { }

	public override void set_Name(string value) { }

	[NullableContext(2)]
	public override void set_Release(string value) { }

	[NullableContext(2)]
	public override void set_TransactionName(string value) { }

}

