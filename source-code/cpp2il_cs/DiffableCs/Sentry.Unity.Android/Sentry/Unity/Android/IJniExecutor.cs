namespace Sentry.Unity.Android;

internal interface IJniExecutor : IDisposable
{

	[NullableContext(2)]
	public TResult Run(Func<TResult> jniOperation, Nullable<TimeSpan> timeout = null) { }

	[NullableContext(1)]
	public void Run(Action jniOperation, Nullable<TimeSpan> timeout = null) { }

}

