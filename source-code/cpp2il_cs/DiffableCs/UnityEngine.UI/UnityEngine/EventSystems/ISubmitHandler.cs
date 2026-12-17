namespace UnityEngine.EventSystems;

public interface ISubmitHandler : IEventSystemHandler
{

	[NullableContext(1)]
	public void OnSubmit(BaseEventData eventData) { }

}

