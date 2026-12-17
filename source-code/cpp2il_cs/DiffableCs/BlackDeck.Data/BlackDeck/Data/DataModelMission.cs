namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelMission : DataModelBase, IDataModelMission
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public IConfigMission blockerConfig; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal bool <GetIsAvailable>b__0(IDataModelMission mission) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_1
	{
		[Nullable(0)]
		public IConfigMission missionPreviousConfig; //Field offset: 0x10

		public <>c__DisplayClass27_1() { }

		internal bool <GetIsAvailable>b__1(IDataModelMission mission) { }

	}

	[Nullable(2)]
	private IConfigMission _cachedConfig; //Field offset: 0x10
	[Nullable(2)]
	private IDataModelMission _cachedPrevMission; //Field offset: 0x18
	[Nullable(2)]
	private IDataModelMission _cachedBlockerMission; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<IDataModelItem> _cachedReward; //Field offset: 0x28
	private bool _cachedIsAvailable; //Field offset: 0x30
	[JsonIgnore]
	private string id; //Field offset: 0x38
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ObscuredBool <Collected>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private ObscuredInt <ValueCurrent>k__BackingField; //Field offset: 0x50

	[JsonIgnore]
	private override IConfigMission BlackDeck.IDataModelMission.Config
	{
		private get { } //Length: 4
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelMission.Id
	{
		private get { } //Length: 4
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelMission.IsAvailable
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelMission.IsComplete
	{
		private get { } //Length: 4
	}

	[JsonIgnore]
	[Nullable(2)]
	private override IDataModelMission BlackDeck.IDataModelMission.PrevMission
	{
		[NullableContext(2)]
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelMission.TargetValue
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelMission.Tier
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override MissionTrigger BlackDeck.IDataModelMission.Trigger
	{
		private get { } //Length: 172
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelMission.ValueCurrent
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	[Nullable(2)]
	public IDataModelMission BlockerMission
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[JsonProperty("c")]
	public internal ObscuredBool Collected
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Collected")]
	public bool CollectedProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	public IConfigMission Config
	{
		 get { } //Length: 768
	}

	[JsonIgnore]
	public string Id
	{
		 get { } //Length: 1044
	}

	[JsonProperty("i")]
	public internal int Index
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Index")]
	public int IndexProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	internal bool IsAvailable
	{
		internal get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsCollected
	{
		 get { } //Length: 20
	}

	[JsonIgnore]
	internal bool IsComplete
	{
		internal get { } //Length: 224
	}

	[JsonIgnore]
	public override bool IsLocked
	{
		 get { } //Length: 384
	}

	[JsonIgnore]
	public override MissionType Type
	{
		 get { } //Length: 172
	}

	[JsonProperty("v")]
	public internal ObscuredInt ValueCurrent
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "ValueCurrent")]
	public int ValueCurrentProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	public DataModelMission(int index, bool collected, int value) { }

	[JsonConstructor]
	public DataModelMission() { }

	private override IConfigMission BlackDeck.IDataModelMission.get_Config() { }

	private override string BlackDeck.IDataModelMission.get_Id() { }

	private override bool BlackDeck.IDataModelMission.get_IsAvailable() { }

	private override bool BlackDeck.IDataModelMission.get_IsComplete() { }

	[NullableContext(2)]
	private override IDataModelMission BlackDeck.IDataModelMission.get_PrevMission() { }

	private override int BlackDeck.IDataModelMission.get_TargetValue() { }

	private override int BlackDeck.IDataModelMission.get_Tier() { }

	private override MissionTrigger BlackDeck.IDataModelMission.get_Trigger() { }

	private override int BlackDeck.IDataModelMission.get_ValueCurrent() { }

	public override void CheckIsAvailable(IDataRootModelMissions missions) { }

	public override void ClearRewardCache() { }

	public virtual bool Equals(object obj) { }

	[NullableContext(2)]
	public IDataModelMission get_BlockerMission() { }

	[CompilerGenerated]
	public ObscuredBool get_Collected() { }

	public bool get_CollectedProto() { }

	public IConfigMission get_Config() { }

	public string get_Id() { }

	[CompilerGenerated]
	public int get_Index() { }

	public int get_IndexProto() { }

	internal bool get_IsAvailable() { }

	public override bool get_IsCollected() { }

	internal bool get_IsComplete() { }

	public override bool get_IsLocked() { }

	public override MissionType get_Type() { }

	[CompilerGenerated]
	public ObscuredInt get_ValueCurrent() { }

	public int get_ValueCurrentProto() { }

	private bool GetIsAvailable(IDataRootModelMissions missions) { }

	internal bool GetIsLocked(int playerRank) { }

	public override IReadOnlyList<IDataModelItem> GetReward(IGameRandom random) { }

	public void ReloadConfig() { }

	[CompilerGenerated]
	internal void set_Collected(ObscuredBool value) { }

	public void set_CollectedProto(bool value) { }

	[CompilerGenerated]
	internal void set_Index(int value) { }

	public void set_IndexProto(int value) { }

	[CompilerGenerated]
	internal void set_ValueCurrent(ObscuredInt value) { }

	public void set_ValueCurrentProto(int value) { }

}

