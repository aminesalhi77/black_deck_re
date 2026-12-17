namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
public sealed class AsyncWillRenderObjectTrigger : AsyncTriggerBase<AsyncUnit>
{

	public AsyncWillRenderObjectTrigger() { }

	public IAsyncOnWillRenderObjectHandler GetOnWillRenderObjectAsyncHandler() { }

	public IAsyncOnWillRenderObjectHandler GetOnWillRenderObjectAsyncHandler(CancellationToken cancellationToken) { }

	private void OnWillRenderObject() { }

	public UniTask OnWillRenderObjectAsync() { }

	public UniTask OnWillRenderObjectAsync(CancellationToken cancellationToken) { }

}

