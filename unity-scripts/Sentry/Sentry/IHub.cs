using System.Collections.Generic;

namespace Sentry;

public interface IHub : ISentryClient, ISentryScopeManager
{
	ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext);

	ISpan? GetSpan();

	void StartSession();

	void PauseSession();

	void ResumeSession();
}
