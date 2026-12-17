namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelTimers : DataRootModelBase, IDataModelTimers
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<ResourceType, ObscuredLong>, ResourceTimerData> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ResourceTimerData <GetAllResourceTimers>b__28_0(KeyValuePair<ResourceType, ObscuredLong> x) { }

	}

	[JsonProperty("Timers")]
	public Dictionary<TimersType, ObscuredLong> Timers; //Field offset: 0x10
	[JsonProperty("Resources")]
	public Dictionary<ResourceType, ObscuredLong> Resources; //Field offset: 0x18
	[JsonProperty("TemporaryResources")]
	public Dictionary<ResourceType, ObscuredLong> TemporaryResources; //Field offset: 0x20
	[JsonProperty("TimeShift")]
	public ObscuredLong TimeShift; //Field offset: 0x28
	[JsonProperty("CTS")]
	public ObscuredLong CheatTimeShift; //Field offset: 0x50
	[JsonProperty("ServerCheatTimeShift")]
	public ObscuredLong ServerCheatTimeShift; //Field offset: 0x78

	[JsonIgnore]
	[ProtoMember(5, Name = "CheatTimeShift")]
	public long CheatTimeShiftProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Resources")]
	public IDictionary<Int32, Int64> ResourcesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "ServerCheatTimeShift")]
	public long ServerCheatTimeShiftProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "TemporaryResources")]
	public IDictionary<Int32, Int64> TemporaryResourcesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Timers")]
	public IDictionary<Int32, Int64> TimersProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "TimeShift")]
	public long TimeShiftProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	public DataRootModelTimers() { }

	public long get_CheatTimeShiftProto() { }

	public IDictionary<Int32, Int64> get_ResourcesProto() { }

	public long get_ServerCheatTimeShiftProto() { }

	public IDictionary<Int32, Int64> get_TemporaryResourcesProto() { }

	public IDictionary<Int32, Int64> get_TimersProto() { }

	public long get_TimeShiftProto() { }

	public override IEnumerable<ResourceTimerData> GetAllResourceTimers() { }

	public override DateTime GetResource(ResourceType key) { }

	public override DateTime GetTempResource(ResourceType key) { }

	public override DateTime GetTimer(TimersType key) { }

	public void set_CheatTimeShiftProto(long value) { }

	public void set_ResourcesProto(IDictionary<Int32, Int64> value) { }

	public void set_ServerCheatTimeShiftProto(long value) { }

	public void set_TemporaryResourcesProto(IDictionary<Int32, Int64> value) { }

	public void set_TimersProto(IDictionary<Int32, Int64> value) { }

	public void set_TimeShiftProto(long value) { }

	public override void SetTimer(TimersType key, DateTime value) { }

}

