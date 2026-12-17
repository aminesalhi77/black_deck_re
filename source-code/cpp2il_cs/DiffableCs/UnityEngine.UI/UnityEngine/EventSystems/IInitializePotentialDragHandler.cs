namespace UnityEngine.EventSystems;

public interface IInitializePotentialDragHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnInitializePotentialDrag(PointerEventData eventData) { }

}

