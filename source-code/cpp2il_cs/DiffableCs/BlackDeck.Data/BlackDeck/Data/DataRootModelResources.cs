namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelResources : DataRootModelBase
{
	[JsonProperty("Resources")]
	public Dictionary<ResourceType, ObscuredInt> Resources; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "Resources")]
	public IDictionary<Int32, Int32> ResourcesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataRootModelResources() { }

	public IDictionary<Int32, Int32> get_ResourcesProto() { }

	public void set_ResourcesProto(IDictionary<Int32, Int32> value) { }

}

