namespace UnityEngine.EventSystems;

public interface IEndDragHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnEndDrag(PointerEventData eventData) { }

}

