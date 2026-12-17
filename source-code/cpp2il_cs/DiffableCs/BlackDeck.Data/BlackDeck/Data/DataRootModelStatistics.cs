namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelStatistics : DataRootModelBase
{
	[JsonProperty("Statistics")]
	public Dictionary<String, ObscuredInt> Statistics; //Field offset: 0x10
	[JsonProperty("ActiveDays")]
	public Dictionary<Int32, ObscuredLong> ActiveDays; //Field offset: 0x18
	[JsonProperty("PurchasesCount")]
	public ObscuredInt PurchasesCount; //Field offset: 0x20
	[JsonProperty("EventToTimeMap")]
	public Dictionary<String, ObscuredLong> EventToTimeMap; //Field offset: 0x38

	[JsonIgnore]
	[ProtoMember(2, Name = "ActiveDays")]
	public IDictionary<Int32, Int64> ActiveDaysProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "EventToTimeMap")]
	public IDictionary<String, Int64> EventToTimeMapProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "PurchasesCount")]
	public int PurchasesCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Statistics")]
	public IDictionary<String, Int32> StatisticsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataRootModelStatistics() { }

	public IDictionary<Int32, Int64> get_ActiveDaysProto() { }

	public IDictionary<String, Int64> get_EventToTimeMapProto() { }

	public int get_PurchasesCountProto() { }

	public IDictionary<String, Int32> get_StatisticsProto() { }

	public void set_ActiveDaysProto(IDictionary<Int32, Int64> value) { }

	public void set_EventToTimeMapProto(IDictionary<String, Int64> value) { }

	public void set_PurchasesCountProto(int value) { }

	public void set_StatisticsProto(IDictionary<String, Int32> value) { }

}

