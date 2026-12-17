namespace BlackDeck.Data;

[ProtoContract]
public sealed class DataModelOffersStatistics : DataModelBase
{
	[CompilerGenerated]
	private ObscuredLong <time>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredInt <value>k__BackingField; //Field offset: 0x38

	[JsonProperty("time")]
	public private ObscuredLong time
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "time")]
	public long timeProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonProperty("value")]
	public private ObscuredInt value
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "value")]
	public int valueProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelOffersStatistics() { }

	public DataModelOffersStatistics(long rawTicks, int value) { }

	[CompilerGenerated]
	public ObscuredLong get_time() { }

	public long get_timeProto() { }

	[CompilerGenerated]
	public ObscuredInt get_value() { }

	public int get_valueProto() { }

	[CompilerGenerated]
	private void set_time(ObscuredLong value) { }

	public void set_timeProto(long value) { }

	[CompilerGenerated]
	private void set_value(ObscuredInt value) { }

	public void set_valueProto(int value) { }

}

