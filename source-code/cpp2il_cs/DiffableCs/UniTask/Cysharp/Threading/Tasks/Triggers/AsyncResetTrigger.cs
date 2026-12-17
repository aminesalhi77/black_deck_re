namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
public sealed class AsyncResetTrigger : AsyncTriggerBase<AsyncUnit>
{

	public AsyncResetTrigger() { }

	public IAsyncResetHandler GetResetAsyncHandler() { }

	public IAsyncResetHandler GetResetAsyncHandler(CancellationToken cancellationToken) { }

	private void Reset() { }

	public UniTask ResetAsync() { }

	public UniTask ResetAsync(CancellationToken cancellationToken) { }

}

