namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class AsyncUpdateSelectedTrigger : AsyncTriggerBase<BaseEventData>, IUpdateSelectedHandler, IEventSystemHandler
{

	public AsyncUpdateSelectedTrigger() { }

	public IAsyncOnUpdateSelectedHandler GetOnUpdateSelectedAsyncHandler() { }

	public IAsyncOnUpdateSelectedHandler GetOnUpdateSelectedAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<BaseEventData> OnUpdateSelectedAsync() { }

	public UniTask<BaseEventData> OnUpdateSelectedAsync(CancellationToken cancellationToken) { }

	private override void UnityEngine.EventSystems.IUpdateSelectedHandler.OnUpdateSelected(BaseEventData eventData) { }

}

