namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelOfferInactive : DataModelOfferBase, IDataOfferInactive, IDataOfferBase
{
	[CompilerGenerated]
	private ObscuredInt <daysInactive>k__BackingField; //Field offset: 0x28

	[JsonIgnore]
	private override int BlackDeck.IDataOfferInactive.DaysInactive
	{
		private get { } //Length: 48
	}

	[JsonProperty("DaysInactive")]
	public internal ObscuredInt daysInactive
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "daysInactive")]
	public int daysInactiveProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "id")]
	public string idProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelOfferInactive() { }

	public DataModelOfferInactive(string id, List<DataModelItem> item, int dayInactive) { }

	private override int BlackDeck.IDataOfferInactive.get_DaysInactive() { }

	[CompilerGenerated]
	public ObscuredInt get_daysInactive() { }

	public int get_daysInactiveProto() { }

	public string get_idProto() { }

	[CompilerGenerated]
	internal void set_daysInactive(ObscuredInt value) { }

	public void set_daysInactiveProto(int value) { }

	public void set_idProto(string value) { }

}

