using Sentry.Protocol;

namespace Sentry;

public interface ITransactionContext : ITraceContext
{
	string Name { get; }

	TransactionNameSource NameSource { get; }
}
