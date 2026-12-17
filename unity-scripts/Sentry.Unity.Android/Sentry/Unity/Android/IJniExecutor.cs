using System;

namespace Sentry.Unity.Android;

internal interface IJniExecutor : IDisposable
{
	TResult? Run<TResult>(Func<TResult?> jniOperation, TimeSpan? timeout = null);

	void Run(Action jniOperation, TimeSpan? timeout = null);
}
