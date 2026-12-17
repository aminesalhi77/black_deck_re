namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelTimers
{
	[JsonProperty("Timers")]
	public Dictionary<TimersType, Int64> Timers; //Field offset: 0x10
	[JsonProperty("Resources")]
	public Dictionary<ResourceType, Int64> Resources; //Field offset: 0x18
	[JsonProperty("TemporaryResources")]
	public Dictionary<ResourceType, Int64> TemporaryResources; //Field offset: 0x20

	public DataModelTimers() { }

	public DateTime GetResource(ResourceType key) { }

	public DateTime GetTempResource(ResourceType key) { }

	public DateTime GetTimer(TimersType key) { }

	public void SetTimer(TimersType key, DateTime value) { }

}

