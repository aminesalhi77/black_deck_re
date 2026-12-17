namespace UnityEngine.EventSystems;

public interface IPointerEnterHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnPointerEnter(PointerEventData eventData) { }

}

