namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class AsyncTriggerEnterTrigger : AsyncTriggerBase<Collider>
{

	public AsyncTriggerEnterTrigger() { }

	public IAsyncOnTriggerEnterHandler GetOnTriggerEnterAsyncHandler() { }

	public IAsyncOnTriggerEnterHandler GetOnTriggerEnterAsyncHandler(CancellationToken cancellationToken) { }

	private void OnTriggerEnter(Collider other) { }

	public UniTask<Collider> OnTriggerEnterAsync() { }

	public UniTask<Collider> OnTriggerEnterAsync(CancellationToken cancellationToken) { }

}

