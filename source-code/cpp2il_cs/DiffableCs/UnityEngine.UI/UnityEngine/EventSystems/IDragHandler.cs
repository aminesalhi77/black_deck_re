namespace UnityEngine.EventSystems;

public interface IDragHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnDrag(PointerEventData eventData) { }

}

