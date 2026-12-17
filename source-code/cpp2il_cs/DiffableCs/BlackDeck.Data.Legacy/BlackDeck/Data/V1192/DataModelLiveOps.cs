namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public class DataModelLiveOps
{
	[CompilerGenerated]
	private LiveOpsStatus <Status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Points>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <IsNew>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsAnnounced>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private bool <IsClaimed>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	private bool <IsNeedStartedPopup>k__BackingField; //Field offset: 0x1B
	[CompilerGenerated]
	private bool <IsNeedEndedPopup>k__BackingField; //Field offset: 0x1C
	[JsonProperty("r")]
	public List<DataModelItem> Rewards; //Field offset: 0x20
	[JsonProperty("i")]
	public DataModelIndexSummon SummonIndex; //Field offset: 0x28

	[JsonProperty("a")]
	public bool IsAnnounced
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("c")]
	public bool IsClaimed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("p2")]
	public bool IsNeedEndedPopup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("p1")]
	public bool IsNeedStartedPopup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("n")]
	public bool IsNew
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("p")]
	public int Points
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("s")]
	public LiveOpsStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelLiveOps() { }

	public DataModelLiveOps(DataModelIndexSummon summonIndex) { }

	[CompilerGenerated]
	public bool get_IsAnnounced() { }

	[CompilerGenerated]
	public bool get_IsClaimed() { }

	[CompilerGenerated]
	public bool get_IsNeedEndedPopup() { }

	[CompilerGenerated]
	public bool get_IsNeedStartedPopup() { }

	[CompilerGenerated]
	public bool get_IsNew() { }

	[CompilerGenerated]
	public int get_Points() { }

	[CompilerGenerated]
	public LiveOpsStatus get_Status() { }

	[CompilerGenerated]
	public void set_IsAnnounced(bool value) { }

	[CompilerGenerated]
	public void set_IsClaimed(bool value) { }

	[CompilerGenerated]
	public void set_IsNeedEndedPopup(bool value) { }

	[CompilerGenerated]
	public void set_IsNeedStartedPopup(bool value) { }

	[CompilerGenerated]
	public void set_IsNew(bool value) { }

	[CompilerGenerated]
	public void set_Points(int value) { }

	[CompilerGenerated]
	public void set_Status(LiveOpsStatus value) { }

}

