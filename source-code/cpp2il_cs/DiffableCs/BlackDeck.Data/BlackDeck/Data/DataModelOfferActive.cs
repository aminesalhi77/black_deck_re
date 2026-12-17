namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelOfferActive : DataModelOfferBase, IDataOfferActive, IDataOfferBase
{
	[CompilerGenerated]
	private bool <BlackDeck.IDataOfferActive.IsMultiSelected>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ObscuredInt <boughtCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private ObscuredFloat <weight>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ObscuredLong <startTime>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private ObscuredLong <endTime>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private ObscuredBool <isShowPopUp>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ObscuredBool <isBought>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private ObscuredBool <isExpired>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private ObscuredBool <isCalendarAvailable>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	private ObscuredBool <isAlerts>k__BackingField; //Field offset: 0xD8

	[JsonIgnore]
	private override int BlackDeck.IDataOfferActive.BoughtCount
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override DateTime BlackDeck.IDataOfferActive.EndTime
	{
		private get { } //Length: 68
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataOfferActive.IsAlerts
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataOfferActive.IsBought
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataOfferActive.IsCalendarAvailable
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataOfferActive.IsMultiSelected
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataOfferActive.IsShowPopUp
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override DateTime BlackDeck.IDataOfferActive.StartTime
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override float BlackDeck.IDataOfferActive.Weight
	{
		private get { } //Length: 48
	}

	[JsonProperty("BoughtCount")]
	public internal ObscuredInt boughtCount
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "boughtCount")]
	public int boughtCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("EndTime")]
	public internal ObscuredLong endTime
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "endTime")]
	public long endTimeProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "id")]
	public string idProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsActive
	{
		 get { } //Length: 68
	}

	[JsonProperty("IsAlerts")]
	public internal ObscuredBool isAlerts
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "isAlerts")]
	public bool isAlertsProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("IsBought")]
	public internal ObscuredBool isBought
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "isBought")]
	public bool isBoughtProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("IsAvailable")]
	public internal ObscuredBool isCalendarAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "isCalendarAvailable")]
	public bool isCalendarAvailableProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("IsExpired")]
	public internal ObscuredBool isExpired
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "isExpired")]
	public bool isExpiredProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("IsShowPopUp")]
	public internal ObscuredBool isShowPopUp
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "isShowPopUp")]
	public bool isShowPopUpProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	public bool IsTimeLimited
	{
		 get { } //Length: 104
	}

	[JsonProperty("StartTime")]
	public internal ObscuredLong startTime
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		internal set { } //Length: 24
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "startTime")]
	public long startTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonProperty("Weight")]
	public internal ObscuredFloat weight
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "weight")]
	public float weightProto
	{
		 get { } //Length: 48
		 set { } //Length: 60
	}

	public DataModelOfferActive(string id, int boughtCount, float weight, long startTime, long endTime, bool isShowPopUp, bool isBought, bool isExpired, bool isCalendarAvailable, bool isAlerts, List<DataModelItem> items = null) { }

	public DataModelOfferActive() { }

	private override int BlackDeck.IDataOfferActive.get_BoughtCount() { }

	private override DateTime BlackDeck.IDataOfferActive.get_EndTime() { }

	private override bool BlackDeck.IDataOfferActive.get_IsAlerts() { }

	private override bool BlackDeck.IDataOfferActive.get_IsBought() { }

	private override bool BlackDeck.IDataOfferActive.get_IsCalendarAvailable() { }

	[CompilerGenerated]
	private override bool BlackDeck.IDataOfferActive.get_IsMultiSelected() { }

	private override bool BlackDeck.IDataOfferActive.get_IsShowPopUp() { }

	private override DateTime BlackDeck.IDataOfferActive.get_StartTime() { }

	private override float BlackDeck.IDataOfferActive.get_Weight() { }

	[CompilerGenerated]
	private override void BlackDeck.IDataOfferActive.set_IsMultiSelected(bool value) { }

	[CompilerGenerated]
	public ObscuredInt get_boughtCount() { }

	public int get_boughtCountProto() { }

	[CompilerGenerated]
	public ObscuredLong get_endTime() { }

	public long get_endTimeProto() { }

	public string get_idProto() { }

	public override bool get_IsActive() { }

	[CompilerGenerated]
	public ObscuredBool get_isAlerts() { }

	public bool get_isAlertsProto() { }

	[CompilerGenerated]
	public ObscuredBool get_isBought() { }

	public bool get_isBoughtProto() { }

	[CompilerGenerated]
	public ObscuredBool get_isCalendarAvailable() { }

	public bool get_isCalendarAvailableProto() { }

	[CompilerGenerated]
	public ObscuredBool get_isExpired() { }

	public bool get_isExpiredProto() { }

	[CompilerGenerated]
	public ObscuredBool get_isShowPopUp() { }

	public bool get_isShowPopUpProto() { }

	public bool get_IsTimeLimited() { }

	[CompilerGenerated]
	public ObscuredLong get_startTime() { }

	public long get_startTimeProto() { }

	[CompilerGenerated]
	public ObscuredFloat get_weight() { }

	public float get_weightProto() { }

	[CompilerGenerated]
	internal void set_boughtCount(ObscuredInt value) { }

	public void set_boughtCountProto(int value) { }

	[CompilerGenerated]
	internal void set_endTime(ObscuredLong value) { }

	public void set_endTimeProto(long value) { }

	public void set_idProto(string value) { }

	[CompilerGenerated]
	internal void set_isAlerts(ObscuredBool value) { }

	public void set_isAlertsProto(bool value) { }

	[CompilerGenerated]
	internal void set_isBought(ObscuredBool value) { }

	public void set_isBoughtProto(bool value) { }

	[CompilerGenerated]
	internal void set_isCalendarAvailable(ObscuredBool value) { }

	public void set_isCalendarAvailableProto(bool value) { }

	[CompilerGenerated]
	internal void set_isExpired(ObscuredBool value) { }

	public void set_isExpiredProto(bool value) { }

	[CompilerGenerated]
	internal void set_isShowPopUp(ObscuredBool value) { }

	public void set_isShowPopUpProto(bool value) { }

	[CompilerGenerated]
	internal void set_startTime(ObscuredLong value) { }

	public void set_startTimeProto(long value) { }

	[CompilerGenerated]
	internal void set_weight(ObscuredFloat value) { }

	public void set_weightProto(float value) { }

}

