namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class TransactionSamplingContext
{
	[CompilerGenerated]
	private readonly ITransactionContext <TransactionContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly IReadOnlyDictionary<String, Object> <CustomSamplingContext>k__BackingField; //Field offset: 0x18

	public TransactionSamplingContext(ITransactionContext transactionContext, IReadOnlyDictionary<String, Object> customSamplingContext) { }

}

