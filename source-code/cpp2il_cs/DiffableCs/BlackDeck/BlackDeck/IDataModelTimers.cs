namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelTimers
{

	public IEnumerable<ResourceTimerData> GetAllResourceTimers() { }

	public DateTime GetResource(ResourceType value) { }

	public DateTime GetTempResource(ResourceType key) { }

	public DateTime GetTimer(TimersType value) { }

	public void SetTimer(TimersType key, DateTime value) { }

}

