namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelTownHall : DataRootModelBase
{
	[JsonProperty("FractionsLevel")]
	public Dictionary<FractionType, ObscuredInt> FractionsLevel; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "FractionsLevel")]
	public IDictionary<Int32, Int32> FractionsLevelProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataRootModelTownHall() { }

	public IDictionary<Int32, Int32> get_FractionsLevelProto() { }

	public void set_FractionsLevelProto(IDictionary<Int32, Int32> value) { }

}

