namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelFuseElement : DataModelBase
{
	private Dictionary<String, String> _slots; //Field offset: 0x10
	[JsonProperty("SlotsState")]
	internal Dictionary<Int32, ObscuredString> SlotsState; //Field offset: 0x18

	[JsonIgnore]
	[Obsolete("[BDM-19730] Since v1.31.1 used property SlotsStateProto")]
	[ProtoMember(1, Name = "Slots")]
	public IDictionary<String, String> SlotsProtoObsolete
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "SlotsState")]
	public IDictionary<Int32, String> SlotsStateProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataModelFuseElement() { }

	public IDictionary<String, String> get_SlotsProtoObsolete() { }

	public IDictionary<Int32, String> get_SlotsStateProto() { }

	public void set_SlotsProtoObsolete(IDictionary<String, String> value) { }

	public void set_SlotsStateProto(IDictionary<Int32, String> value) { }

}

