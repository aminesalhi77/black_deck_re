namespace UnityEngine.EventSystems;

public interface IUpdateSelectedHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnUpdateSelected(BaseEventData eventData) { }

}

