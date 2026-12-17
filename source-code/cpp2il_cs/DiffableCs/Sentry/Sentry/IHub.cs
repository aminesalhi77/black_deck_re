namespace Sentry;

[NullableContext(2)]
public interface IHub : ISentryClient, ISentryScopeManager
{

	public ISpan GetSpan() { }

	public void PauseSession() { }

	public void ResumeSession() { }

	public void StartSession() { }

	[NullableContext(1)]
	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

}

