namespace Sentry.Extensibility;

[NullableContext(1)]
public interface IBackgroundWorker
{

	public int QueuedItems
	{
		 get { } //Length: 0
	}

	public bool EnqueueEnvelope(Envelope envelope) { }

	public Task FlushAsync(TimeSpan timeout) { }

	public int get_QueuedItems() { }

}

