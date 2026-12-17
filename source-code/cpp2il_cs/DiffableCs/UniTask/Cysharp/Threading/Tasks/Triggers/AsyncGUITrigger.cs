namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
public sealed class AsyncGUITrigger : AsyncTriggerBase<AsyncUnit>
{

	public AsyncGUITrigger() { }

	public IAsyncOnGUIHandler GetOnGUIAsyncHandler() { }

	public IAsyncOnGUIHandler GetOnGUIAsyncHandler(CancellationToken cancellationToken) { }

	private void OnGUI() { }

	public UniTask OnGUIAsync() { }

	public UniTask OnGUIAsync(CancellationToken cancellationToken) { }

}

