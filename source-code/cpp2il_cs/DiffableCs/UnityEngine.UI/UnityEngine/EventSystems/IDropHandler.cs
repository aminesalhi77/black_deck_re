namespace UnityEngine.EventSystems;

public interface IDropHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnDrop(PointerEventData eventData) { }

}

