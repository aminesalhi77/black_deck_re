namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelGuildShop : DataRootModelBase, IDataModelGuildShop
{
	[JsonProperty("gsl")]
	internal Dictionary<String, Int32> limits; //Field offset: 0x10
	[JsonProperty("gsts")]
	internal Dictionary<String, Int64> timerSlots; //Field offset: 0x18
	[JsonProperty("gstsa")]
	internal ObscuredInt timerSlotsAlert; //Field offset: 0x20
	[JsonProperty("igsa")]
	internal ObscuredBool isAlert; //Field offset: 0x34

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuildShop.IsAlert
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelGuildShop.Limits
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Int64> BlackDeck.IDataModelGuildShop.TimerSlots
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuildShop.TimerSlotsAlert
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "isAlert")]
	public bool isAlertProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "limits")]
	public Dictionary<String, Int32> limitsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "TimerSlotsAlert")]
	public int timerSlotsAlertProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "TimerSlots")]
	public Dictionary<String, Int64> timerSlotsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelGuildShop() { }

	private override bool BlackDeck.IDataModelGuildShop.get_IsAlert() { }

	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelGuildShop.get_Limits() { }

	private override IReadOnlyDictionary<String, Int64> BlackDeck.IDataModelGuildShop.get_TimerSlots() { }

	private override int BlackDeck.IDataModelGuildShop.get_TimerSlotsAlert() { }

	public bool get_isAlertProto() { }

	public Dictionary<String, Int32> get_limitsProto() { }

	public int get_timerSlotsAlertProto() { }

	public Dictionary<String, Int64> get_timerSlotsProto() { }

	public void set_isAlertProto(bool value) { }

	public void set_limitsProto(Dictionary<String, Int32> value) { }

	public void set_timerSlotsAlertProto(int value) { }

	public void set_timerSlotsProto(Dictionary<String, Int64> value) { }

}

