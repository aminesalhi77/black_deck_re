namespace UnityEngine.EventSystems;

public interface IPointerExitHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnPointerExit(PointerEventData eventData) { }

}

