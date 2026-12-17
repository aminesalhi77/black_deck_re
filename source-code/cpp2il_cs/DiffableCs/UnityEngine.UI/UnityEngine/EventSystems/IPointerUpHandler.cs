namespace UnityEngine.EventSystems;

public interface IPointerUpHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnPointerUp(PointerEventData eventData) { }

}

