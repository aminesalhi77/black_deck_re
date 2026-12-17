using System;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Protocol.Envelopes;

namespace Sentry.Unity;

internal class WebBackgroundWorker : IBackgroundWorker
{
	private readonly SentryMonoBehaviour _behaviour;

	private readonly UnityWebRequestTransport _transport;

	public int QueuedItems { get; }

	public WebBackgroundWorker(SentryUnityOptions options, SentryMonoBehaviour behaviour)
	{
	}

	public bool EnqueueEnvelope(Envelope envelope)
	{
		return false;
	}

	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}
}
