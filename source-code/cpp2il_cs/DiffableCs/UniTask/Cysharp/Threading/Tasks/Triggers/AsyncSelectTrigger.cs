namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class AsyncSelectTrigger : AsyncTriggerBase<BaseEventData>, ISelectHandler, IEventSystemHandler
{

	public AsyncSelectTrigger() { }

	public IAsyncOnSelectHandler GetOnSelectAsyncHandler() { }

	public IAsyncOnSelectHandler GetOnSelectAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<BaseEventData> OnSelectAsync() { }

	public UniTask<BaseEventData> OnSelectAsync(CancellationToken cancellationToken) { }

	private override void UnityEngine.EventSystems.ISelectHandler.OnSelect(BaseEventData eventData) { }

}

