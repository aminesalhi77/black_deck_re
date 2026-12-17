namespace UnityEngine.EventSystems;

public interface IScrollHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnScroll(PointerEventData eventData) { }

}

