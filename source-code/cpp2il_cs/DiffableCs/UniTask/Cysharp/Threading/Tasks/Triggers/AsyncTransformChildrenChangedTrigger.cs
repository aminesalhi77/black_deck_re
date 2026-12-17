namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
public sealed class AsyncTransformChildrenChangedTrigger : AsyncTriggerBase<AsyncUnit>
{

	public AsyncTransformChildrenChangedTrigger() { }

	public IAsyncOnTransformChildrenChangedHandler GetOnTransformChildrenChangedAsyncHandler() { }

	public IAsyncOnTransformChildrenChangedHandler GetOnTransformChildrenChangedAsyncHandler(CancellationToken cancellationToken) { }

	private void OnTransformChildrenChanged() { }

	public UniTask OnTransformChildrenChangedAsync() { }

	public UniTask OnTransformChildrenChangedAsync(CancellationToken cancellationToken) { }

}

