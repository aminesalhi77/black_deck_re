namespace Sentry.Internal;

[NullableContext(1)]
internal interface ITransactionProfilerFactory
{

	public ITransactionProfiler Start(ITransactionTracer transaction, CancellationToken cancellationToken) { }

}

