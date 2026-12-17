namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class DynamicSamplingContext
{
	public static readonly DynamicSamplingContext Empty; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<String, String> <Items>k__BackingField; //Field offset: 0x10

	public IReadOnlyDictionary<String, String> Items
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static DynamicSamplingContext() { }

	private DynamicSamplingContext(IReadOnlyDictionary<String, String> items) { }

	[NullableContext(2)]
	private DynamicSamplingContext(SentryId traceId, string publicKey, Nullable<Boolean> sampled, Nullable<Double> sampleRate = null, Nullable<Double> sampleRand = null, string release = null, string environment = null, string transactionName = null) { }

	public static DynamicSamplingContext CreateFromPropagationContext(SentryPropagationContext propagationContext, SentryOptions options) { }

	public static DynamicSamplingContext CreateFromTransaction(TransactionTracer transaction, SentryOptions options) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<String, String> get_Items() { }

}

