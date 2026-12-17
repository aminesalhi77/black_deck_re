namespace UnityEngine.EventSystems;

public interface IDeselectHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnDeselect(BaseEventData eventData) { }

}

