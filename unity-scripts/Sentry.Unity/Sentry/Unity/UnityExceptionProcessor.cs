using System;
using Sentry.Extensibility;

namespace Sentry.Unity;

public class UnityExceptionProcessor : ISentryEventExceptionProcessor
{
	public void Process(Exception exception, SentryEvent sentryEvent)
	{
	}
}
