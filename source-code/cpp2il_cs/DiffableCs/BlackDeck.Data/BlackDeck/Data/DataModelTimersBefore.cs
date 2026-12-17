namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelTimersBefore : DataModelBase
{
	[JsonProperty("Timers")]
	public Dictionary<TimersType, ObscuredLong> Timers; //Field offset: 0x10
	[JsonProperty("Resources")]
	public Dictionary<ResourceType, ObscuredLong> Resources; //Field offset: 0x18
	[JsonProperty("TemporaryResources")]
	public Dictionary<ResourceType, ObscuredLong> TemporaryResources; //Field offset: 0x20

	[JsonIgnore]
	[ProtoMember(2, Name = "Resources")]
	public IDictionary<Int32, Int64> ResourcesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "TemporaryResources")]
	public IDictionary<Int32, Int64> TemporaryResourcesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Timers")]
	public IDictionary<Int32, Int64> TimersProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataModelTimersBefore() { }

	public IDictionary<Int32, Int64> get_ResourcesProto() { }

	public IDictionary<Int32, Int64> get_TemporaryResourcesProto() { }

	public IDictionary<Int32, Int64> get_TimersProto() { }

	public void set_ResourcesProto(IDictionary<Int32, Int64> value) { }

	public void set_TemporaryResourcesProto(IDictionary<Int32, Int64> value) { }

	public void set_TimersProto(IDictionary<Int32, Int64> value) { }

}

