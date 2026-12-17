namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelSparringPitSlot : DataModelBase, IDataModelSparringPitSlot
{
	[CompilerGenerated]
	private string <cardId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredInt <level>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ObscuredLong <timer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ObscuredInt <timeToLevelUp>k__BackingField; //Field offset: 0x58

	[JsonIgnore]
	private override string BlackDeck.IDataModelSparringPitSlot.CardId
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelSparringPitSlot.Level
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override DateTime BlackDeck.IDataModelSparringPitSlot.Timer
	{
		private get { } //Length: 68
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelSparringPitSlot.TimeToLevelUp
	{
		private get { } //Length: 48
	}

	[JsonProperty("cardId")]
	public string cardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "cardId")]
	public string cardIdProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("level")]
	public ObscuredInt level
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "level")]
	public int levelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("timer")]
	public ObscuredLong timer
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "timer")]
	public long timerProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonProperty("timeToLevelUp")]
	public ObscuredInt timeToLevelUp
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "timeToLevelUp")]
	public int timeToLevelUpProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelSparringPitSlot() { }

	private override string BlackDeck.IDataModelSparringPitSlot.get_CardId() { }

	private override int BlackDeck.IDataModelSparringPitSlot.get_Level() { }

	private override DateTime BlackDeck.IDataModelSparringPitSlot.get_Timer() { }

	private override int BlackDeck.IDataModelSparringPitSlot.get_TimeToLevelUp() { }

	[CompilerGenerated]
	public string get_cardId() { }

	public string get_cardIdProto() { }

	[CompilerGenerated]
	public ObscuredInt get_level() { }

	public int get_levelProto() { }

	[CompilerGenerated]
	public ObscuredLong get_timer() { }

	public long get_timerProto() { }

	[CompilerGenerated]
	public ObscuredInt get_timeToLevelUp() { }

	public int get_timeToLevelUpProto() { }

	[CompilerGenerated]
	public void set_cardId(string value) { }

	public void set_cardIdProto(string value) { }

	[CompilerGenerated]
	public void set_level(ObscuredInt value) { }

	public void set_levelProto(int value) { }

	[CompilerGenerated]
	public void set_timer(ObscuredLong value) { }

	public void set_timerProto(long value) { }

	[CompilerGenerated]
	public void set_timeToLevelUp(ObscuredInt value) { }

	public void set_timeToLevelUpProto(int value) { }

}

