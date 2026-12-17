namespace Sentry.Internal;

[NullableContext(1)]
internal interface ITransactionProfiler
{

	public ISerializable Collect(SentryTransaction transaction) { }

	public void Finish() { }

}

