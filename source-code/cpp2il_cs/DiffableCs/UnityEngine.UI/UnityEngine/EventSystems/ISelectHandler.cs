namespace UnityEngine.EventSystems;

public interface ISelectHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnSelect(BaseEventData eventData) { }

}

