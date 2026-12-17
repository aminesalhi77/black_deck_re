namespace UnityEngine.EventSystems;

public interface IPointerClickHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnPointerClick(PointerEventData eventData) { }

}

