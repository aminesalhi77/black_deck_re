namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
internal struct AsyncCallState
{
	private readonly object responseHeadersAsync; //Field offset: 0x0
	private readonly object getStatusFunc; //Field offset: 0x8
	private readonly object getTrailersFunc; //Field offset: 0x10
	private readonly object disposeAction; //Field offset: 0x18
	[Nullable(2)]
	private readonly object callbackState; //Field offset: 0x20

	internal AsyncCallState(Func<Object, Task`1<Metadata>> responseHeadersAsync, Func<Object, Status> getStatusFunc, Func<Object, Metadata> getTrailersFunc, Action<Object> disposeAction, object callbackState) { }

	internal void Dispose() { }

}

