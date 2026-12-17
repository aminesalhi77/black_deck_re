namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelSparringPit : DataRootModelBase
{
	[JsonProperty("Slots")]
	public List<DataModelSparringPitSlot> Slots; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "Slots")]
	public List<DataModelSparringPitSlot> SlotsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelSparringPit() { }

	public List<DataModelSparringPitSlot> get_SlotsProto() { }

	public void set_SlotsProto(List<DataModelSparringPitSlot> value) { }

}

