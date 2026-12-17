namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelIndexEquipmentLevelUpLevel : DataModelBase
{
	[JsonProperty("v")]
	public List<ObscuredInt> values; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "values")]
	public IList<Int32> valuesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataModelIndexEquipmentLevelUpLevel() { }

	public IList<Int32> get_valuesProto() { }

	public void set_valuesProto(IList<Int32> value) { }

}

