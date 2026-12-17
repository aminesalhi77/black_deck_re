namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class TransactionContext : SpanContext, ITransactionContext, ITraceContext
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private TransactionNameSource <NameSource>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Nullable<Boolean> <IsParentSampled>k__BackingField; //Field offset: 0x6C

	public override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override TransactionNameSource NameSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TransactionContext(string name, string operation, Nullable<SpanId> spanId = null, Nullable<SpanId> parentSpanId = null, Nullable<SentryId> traceId = null, string description = "", Nullable<SpanStatus> status = null, Nullable<Boolean> isSampled = null, Nullable<Boolean> isParentSampled = null, TransactionNameSource nameSource = 0) { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override TransactionNameSource get_NameSource() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_NameSource(TransactionNameSource value) { }

}

