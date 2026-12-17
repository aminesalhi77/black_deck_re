namespace UnityEngine.EventSystems;

public interface IBeginDragHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnBeginDrag(PointerEventData eventData) { }

}

