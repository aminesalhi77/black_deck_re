namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelMissions : DataRootModelBase, IDataRootModelMissions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IDataModelMission, Boolean> predicate; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		[NullableContext(0)]
		internal bool <BlackDeck.IDataRootModelMissions.GetMissions>b__0(DataModelMission m) { }

	}

	[CompilerGenerated]
	private List<DataModelMission> <Missions>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<MissionType, Int32> <Tiers>k__BackingField; //Field offset: 0x18

	[JsonIgnore]
	private override IReadOnlyList<IDataModelMission> BlackDeck.IDataRootModelMissions.Missions
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<MissionType, Int32> BlackDeck.IDataRootModelMissions.Tiers
	{
		private get { } //Length: 8
	}

	[JsonProperty("Missions")]
	public List<DataModelMission> Missions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Missions")]
	public List<DataModelMission> MissionsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("Tiers")]
	public Dictionary<MissionType, Int32> Tiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Tiers")]
	public IDictionary<Int32, Int32> TiersProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonConstructor]
	public DataRootModelMissions() { }

	private override IReadOnlyList<IDataModelMission> BlackDeck.IDataRootModelMissions.get_Missions() { }

	private override IReadOnlyDictionary<MissionType, Int32> BlackDeck.IDataRootModelMissions.get_Tiers() { }

	private override IDataModelMission BlackDeck.IDataRootModelMissions.GetMission(Func<IDataModelMission, Boolean> predicate) { }

	private override IEnumerable<IDataModelMission> BlackDeck.IDataRootModelMissions.GetMissions(Func<IDataModelMission, Boolean> predicate) { }

	[CompilerGenerated]
	public List<DataModelMission> get_Missions() { }

	public List<DataModelMission> get_MissionsProto() { }

	[CompilerGenerated]
	public Dictionary<MissionType, Int32> get_Tiers() { }

	public IDictionary<Int32, Int32> get_TiersProto() { }

	[CompilerGenerated]
	public void set_Missions(List<DataModelMission> value) { }

	public void set_MissionsProto(List<DataModelMission> value) { }

	[CompilerGenerated]
	public void set_Tiers(Dictionary<MissionType, Int32> value) { }

	public void set_TiersProto(IDictionary<Int32, Int32> value) { }

}

