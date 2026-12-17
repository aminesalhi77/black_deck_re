namespace BlackDeck.Data.V1192;

public sealed class DataModelOfferActive : DataModelOfferBase
{
	[CompilerGenerated]
	private int <boughtCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <weight>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private long <startTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <endTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <isShowPopUp>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <isBought>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private bool <isExpired>k__BackingField; //Field offset: 0x32
	[CompilerGenerated]
	private bool <isCalendarAvailable>k__BackingField; //Field offset: 0x33
	[CompilerGenerated]
	private bool <isAlerts>k__BackingField; //Field offset: 0x34

	[JsonProperty("BoughtCount")]
	public private int boughtCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("EndTime")]
	public private long endTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("IsAlerts")]
	public private bool isAlerts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("IsBought")]
	public private bool isBought
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("IsAvailable")]
	public private bool isCalendarAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("IsExpired")]
	public private bool isExpired
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("IsShowPopUp")]
	public private bool isShowPopUp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("StartTime")]
	public private long startTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Weight")]
	public private float weight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[NullableContext(1)]
	public DataModelOfferActive(string id, int boughtCount, float weight, long startTime, long endTime, bool isShowPopUp, bool isBought, bool isExpired, bool isCalendarAvailable, bool isAlerts, List<DataModelItem> items = null) { }

	public DataModelOfferActive() { }

	[CompilerGenerated]
	public int get_boughtCount() { }

	[CompilerGenerated]
	public long get_endTime() { }

	[CompilerGenerated]
	public bool get_isAlerts() { }

	[CompilerGenerated]
	public bool get_isBought() { }

	[CompilerGenerated]
	public bool get_isCalendarAvailable() { }

	[CompilerGenerated]
	public bool get_isExpired() { }

	[CompilerGenerated]
	public bool get_isShowPopUp() { }

	[CompilerGenerated]
	public long get_startTime() { }

	[CompilerGenerated]
	public float get_weight() { }

	[CompilerGenerated]
	private void set_boughtCount(int value) { }

	[CompilerGenerated]
	private void set_endTime(long value) { }

	[CompilerGenerated]
	private void set_isAlerts(bool value) { }

	[CompilerGenerated]
	private void set_isBought(bool value) { }

	[CompilerGenerated]
	private void set_isCalendarAvailable(bool value) { }

	[CompilerGenerated]
	private void set_isExpired(bool value) { }

	[CompilerGenerated]
	private void set_isShowPopUp(bool value) { }

	[CompilerGenerated]
	private void set_startTime(long value) { }

	[CompilerGenerated]
	private void set_weight(float value) { }

}

