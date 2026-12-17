namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class AsyncMoveTrigger : AsyncTriggerBase<AxisEventData>, IMoveHandler, IEventSystemHandler
{

	public AsyncMoveTrigger() { }

	public IAsyncOnMoveHandler GetOnMoveAsyncHandler() { }

	public IAsyncOnMoveHandler GetOnMoveAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<AxisEventData> OnMoveAsync() { }

	public UniTask<AxisEventData> OnMoveAsync(CancellationToken cancellationToken) { }

	private override void UnityEngine.EventSystems.IMoveHandler.OnMove(AxisEventData eventData) { }

}

