namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(2)]
internal sealed class GrpcEventSource : EventSource
{
	[Nullable(1)]
	public static readonly GrpcEventSource Log; //Field offset: 0x0
	private long _totalCalls; //Field offset: 0x20
	private long _currentCalls; //Field offset: 0x28
	private long _messageSent; //Field offset: 0x30
	private long _messageReceived; //Field offset: 0x38
	private long _callsFailed; //Field offset: 0x40
	private long _callsDeadlineExceeded; //Field offset: 0x48

	private static GrpcEventSource() { }

	internal GrpcEventSource() { }

	[Event(4, Level = EventLevel::Error (2))]
	public void CallDeadlineExceeded() { }

	[Event(3, Level = EventLevel::Error (2))]
	public void CallFailed(StatusCode statusCode) { }

	[Event(1, Level = EventLevel::Verbose (5))]
	[NullableContext(1)]
	public void CallStart(string method) { }

	[Event(2, Level = EventLevel::Verbose (5))]
	public void CallStop() { }

	[Event(6, Level = EventLevel::Verbose (5))]
	public void MessageReceived() { }

	[Event(5, Level = EventLevel::Verbose (5))]
	public void MessageSent() { }

}

