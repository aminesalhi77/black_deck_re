namespace UnityEngine.EventSystems;

public interface IPointerMoveHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnPointerMove(PointerEventData eventData) { }

}

