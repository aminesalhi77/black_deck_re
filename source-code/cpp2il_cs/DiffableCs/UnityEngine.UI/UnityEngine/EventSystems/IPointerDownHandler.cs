namespace UnityEngine.EventSystems;

public interface IPointerDownHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnPointerDown(PointerEventData eventData) { }

}

