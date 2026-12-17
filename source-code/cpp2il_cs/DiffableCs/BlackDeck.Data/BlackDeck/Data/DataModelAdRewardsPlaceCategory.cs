namespace BlackDeck.Data;

[ProtoContract]
public class DataModelAdRewardsPlaceCategory : DataModelBase, IDataModelAdRewardsPlaceCategory
{
	[CompilerGenerated]
	private ObscuredInt <DayCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredInt <ConsecutiveCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private ObscuredInt <TotalCount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ObscuredLong <CooldownTime>k__BackingField; //Field offset: 0x50

	private override int BlackDeck.IDataModelAdRewardsPlaceCategory.ConsecutiveCount
	{
		private get { } //Length: 48
	}

	private override long BlackDeck.IDataModelAdRewardsPlaceCategory.CooldownTime
	{
		private get { } //Length: 48
	}

	private override int BlackDeck.IDataModelAdRewardsPlaceCategory.DayCount
	{
		private get { } //Length: 48
	}

	private override int BlackDeck.IDataModelAdRewardsPlaceCategory.TotalCount
	{
		private get { } //Length: 48
	}

	[JsonProperty("c1")]
	public internal ObscuredInt ConsecutiveCount
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "ConsecutiveCount")]
	public int ConsecutiveCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("t")]
	public internal ObscuredLong CooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "CooldownTime")]
	public long CooldownTimeProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonProperty("c")]
	public internal ObscuredInt DayCount
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "DayCount")]
	public int DayCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("c2")]
	public internal ObscuredInt TotalCount
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "TotalCount")]
	public int TotalCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelAdRewardsPlaceCategory() { }

	private override int BlackDeck.IDataModelAdRewardsPlaceCategory.get_ConsecutiveCount() { }

	private override long BlackDeck.IDataModelAdRewardsPlaceCategory.get_CooldownTime() { }

	private override int BlackDeck.IDataModelAdRewardsPlaceCategory.get_DayCount() { }

	private override int BlackDeck.IDataModelAdRewardsPlaceCategory.get_TotalCount() { }

	[CompilerGenerated]
	public ObscuredInt get_ConsecutiveCount() { }

	public int get_ConsecutiveCountProto() { }

	[CompilerGenerated]
	public ObscuredLong get_CooldownTime() { }

	public long get_CooldownTimeProto() { }

	[CompilerGenerated]
	public ObscuredInt get_DayCount() { }

	public int get_DayCountProto() { }

	[CompilerGenerated]
	public ObscuredInt get_TotalCount() { }

	public int get_TotalCountProto() { }

	[CompilerGenerated]
	internal void set_ConsecutiveCount(ObscuredInt value) { }

	public void set_ConsecutiveCountProto(int value) { }

	[CompilerGenerated]
	internal void set_CooldownTime(ObscuredLong value) { }

	public void set_CooldownTimeProto(long value) { }

	[CompilerGenerated]
	internal void set_DayCount(ObscuredInt value) { }

	public void set_DayCountProto(int value) { }

	[CompilerGenerated]
	internal void set_TotalCount(ObscuredInt value) { }

	public void set_TotalCountProto(int value) { }

}

