namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncJointBreakTrigger : AsyncTriggerBase<Single>
{

	public AsyncJointBreakTrigger() { }

	[NullableContext(1)]
	public IAsyncOnJointBreakHandler GetOnJointBreakAsyncHandler() { }

	[NullableContext(1)]
	public IAsyncOnJointBreakHandler GetOnJointBreakAsyncHandler(CancellationToken cancellationToken) { }

	private void OnJointBreak(float breakForce) { }

	public UniTask<Single> OnJointBreakAsync() { }

	public UniTask<Single> OnJointBreakAsync(CancellationToken cancellationToken) { }

}

