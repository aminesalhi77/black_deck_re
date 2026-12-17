namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelLiveOps : DataModelBase, IDataModelLiveOps
{
	[CompilerGenerated]
	private LiveOpsStatus <Status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredInt <Points>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private ObscuredBool <IsNew>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ObscuredBool <IsAnnounced>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private ObscuredBool <IsClaimed>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ObscuredInt <Position>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private ObscuredBool <IsNeedStartedPopup>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private ObscuredBool <IsNeedEndedPopup>k__BackingField; //Field offset: 0x6C
	[JsonProperty("r")]
	public List<DataModelItem> Rewards; //Field offset: 0x78
	[JsonProperty("i")]
	public DataModelIndexSummon SummonIndex; //Field offset: 0x80
	[CompilerGenerated]
	private ObscuredLong <UpdateTime>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private ObscuredLong <TriggeredTime>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ObscuredLong <ShopRefreshTime>k__BackingField; //Field offset: 0xD8
	[Nullable(2)]
	private IConfigLiveOpsEvent _config; //Field offset: 0x100

	[JsonIgnore]
	private override bool BlackDeck.IDataModelLiveOps.IsAnnounced
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelLiveOps.IsClaimed
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelLiveOps.IsNeedEndedPopup
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelLiveOps.IsNeedStartedPopup
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelLiveOps.IsNew
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelLiveOps.Points
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelLiveOps.Position
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelLiveOps.Rewards
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelLiveOps.ShopRefreshTime
	{
		private get { } //Length: 52
	}

	[JsonIgnore]
	private override LiveOpsStatus BlackDeck.IDataModelLiveOps.Status
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelLiveOps.TriggeredTime
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelLiveOps.UpdateTime
	{
		private get { } //Length: 52
	}

	[JsonIgnore]
	public override bool IsActiveStatus
	{
		 get { } //Length: 20
	}

	[JsonProperty("a")]
	public internal ObscuredBool IsAnnounced
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "IsAnnounced")]
	public bool IsAnnouncedProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("c")]
	public internal ObscuredBool IsClaimed
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "IsClaimed")]
	public bool IsClaimedProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("p2")]
	public internal ObscuredBool IsNeedEndedPopup
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "IsNeedEndedPopup")]
	public bool IsNeedEndedPopupProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("p1")]
	public internal ObscuredBool IsNeedStartedPopup
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "IsNeedStartedPopup")]
	public bool IsNeedStartedPopupProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("n")]
	public internal ObscuredBool IsNew
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "IsNew")]
	public bool IsNewProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("p")]
	public internal ObscuredInt Points
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Points")]
	public int PointsProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("pn")]
	public internal ObscuredInt Position
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "Position")]
	public int PositionProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Rewards")]
	public List<DataModelItem> RewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("srt")]
	public internal ObscuredLong ShopRefreshTime
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		internal set { } //Length: 24
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "ShopRefreshTime")]
	public long ShopRefreshTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonProperty("s")]
	public internal LiveOpsStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Status")]
	public int StatusProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "SummonIndex")]
	public DataModelIndexSummon SummonIndexProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("tt")]
	public internal ObscuredLong TriggeredTime
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(12, Name = "TriggeredTime")]
	public long TriggeredTimeProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonProperty("t")]
	public internal ObscuredLong UpdateTime
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		internal set { } //Length: 24
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "UpdateTime")]
	public long UpdateTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonConstructor]
	public DataModelLiveOps() { }

	public DataModelLiveOps(DataModelIndexSummon summonIndex) { }

	private override bool BlackDeck.IDataModelLiveOps.get_IsAnnounced() { }

	private override bool BlackDeck.IDataModelLiveOps.get_IsClaimed() { }

	private override bool BlackDeck.IDataModelLiveOps.get_IsNeedEndedPopup() { }

	private override bool BlackDeck.IDataModelLiveOps.get_IsNeedStartedPopup() { }

	private override bool BlackDeck.IDataModelLiveOps.get_IsNew() { }

	private override int BlackDeck.IDataModelLiveOps.get_Points() { }

	private override int BlackDeck.IDataModelLiveOps.get_Position() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelLiveOps.get_Rewards() { }

	private override long BlackDeck.IDataModelLiveOps.get_ShopRefreshTime() { }

	private override LiveOpsStatus BlackDeck.IDataModelLiveOps.get_Status() { }

	private override long BlackDeck.IDataModelLiveOps.get_TriggeredTime() { }

	private override long BlackDeck.IDataModelLiveOps.get_UpdateTime() { }

	public override bool get_IsActiveStatus() { }

	[CompilerGenerated]
	public ObscuredBool get_IsAnnounced() { }

	public bool get_IsAnnouncedProto() { }

	[CompilerGenerated]
	public ObscuredBool get_IsClaimed() { }

	public bool get_IsClaimedProto() { }

	[CompilerGenerated]
	public ObscuredBool get_IsNeedEndedPopup() { }

	public bool get_IsNeedEndedPopupProto() { }

	[CompilerGenerated]
	public ObscuredBool get_IsNeedStartedPopup() { }

	public bool get_IsNeedStartedPopupProto() { }

	[CompilerGenerated]
	public ObscuredBool get_IsNew() { }

	public bool get_IsNewProto() { }

	[CompilerGenerated]
	public ObscuredInt get_Points() { }

	public int get_PointsProto() { }

	[CompilerGenerated]
	public ObscuredInt get_Position() { }

	public int get_PositionProto() { }

	public List<DataModelItem> get_RewardsProto() { }

	[CompilerGenerated]
	public ObscuredLong get_ShopRefreshTime() { }

	public long get_ShopRefreshTimeProto() { }

	[CompilerGenerated]
	public LiveOpsStatus get_Status() { }

	public int get_StatusProto() { }

	public DataModelIndexSummon get_SummonIndexProto() { }

	[CompilerGenerated]
	public ObscuredLong get_TriggeredTime() { }

	public long get_TriggeredTimeProto() { }

	[CompilerGenerated]
	public ObscuredLong get_UpdateTime() { }

	public long get_UpdateTimeProto() { }

	public IConfigLiveOpsEvent GetConfig(string liveOpsId) { }

	[CompilerGenerated]
	internal void set_IsAnnounced(ObscuredBool value) { }

	public void set_IsAnnouncedProto(bool value) { }

	[CompilerGenerated]
	internal void set_IsClaimed(ObscuredBool value) { }

	public void set_IsClaimedProto(bool value) { }

	[CompilerGenerated]
	internal void set_IsNeedEndedPopup(ObscuredBool value) { }

	public void set_IsNeedEndedPopupProto(bool value) { }

	[CompilerGenerated]
	internal void set_IsNeedStartedPopup(ObscuredBool value) { }

	public void set_IsNeedStartedPopupProto(bool value) { }

	[CompilerGenerated]
	internal void set_IsNew(ObscuredBool value) { }

	public void set_IsNewProto(bool value) { }

	[CompilerGenerated]
	internal void set_Points(ObscuredInt value) { }

	public void set_PointsProto(int value) { }

	[CompilerGenerated]
	internal void set_Position(ObscuredInt value) { }

	public void set_PositionProto(int value) { }

	public void set_RewardsProto(List<DataModelItem> value) { }

	[CompilerGenerated]
	internal void set_ShopRefreshTime(ObscuredLong value) { }

	public void set_ShopRefreshTimeProto(long value) { }

	[CompilerGenerated]
	internal void set_Status(LiveOpsStatus value) { }

	public void set_StatusProto(int value) { }

	public void set_SummonIndexProto(DataModelIndexSummon value) { }

	[CompilerGenerated]
	internal void set_TriggeredTime(ObscuredLong value) { }

	public void set_TriggeredTimeProto(long value) { }

	[CompilerGenerated]
	internal void set_UpdateTime(ObscuredLong value) { }

	public void set_UpdateTimeProto(long value) { }

}

