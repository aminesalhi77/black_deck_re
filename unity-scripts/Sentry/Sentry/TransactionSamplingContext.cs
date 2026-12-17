using System.Collections.Generic;

namespace Sentry;

public class TransactionSamplingContext
{
	private readonly ITransactionContext TransactionContext;

	private readonly IReadOnlyDictionary<string, object?> CustomSamplingContext;

	public TransactionSamplingContext(ITransactionContext transactionContext, IReadOnlyDictionary<string, object?> customSamplingContext)
	{
	}
}
