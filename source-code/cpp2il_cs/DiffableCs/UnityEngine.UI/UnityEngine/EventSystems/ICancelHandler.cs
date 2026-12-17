namespace UnityEngine.EventSystems;

public interface ICancelHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnCancel(BaseEventData eventData) { }

}

