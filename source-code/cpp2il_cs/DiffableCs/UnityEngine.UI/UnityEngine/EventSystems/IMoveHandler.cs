namespace UnityEngine.EventSystems;

public interface IMoveHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnMove(AxisEventData eventData) { }

}

