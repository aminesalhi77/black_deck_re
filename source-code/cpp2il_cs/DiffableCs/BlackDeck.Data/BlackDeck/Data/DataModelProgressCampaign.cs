namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelProgressCampaign : DataModelBase, IDataModelProgressCampaign
{
	[CompilerGenerated]
	private int <Status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Starts>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private List<ObscuredInt> <Wins>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<ObscuredInt> <Stars>k__BackingField; //Field offset: 0x20

	[JsonIgnore]
	private override int BlackDeck.IDataModelProgressCampaign.Starts
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelProgressCampaign.Status
	{
		private get { } //Length: 8
	}

	[JsonProperty("st")]
	public List<ObscuredInt> Stars
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Stars")]
	public IList<Int32> StarsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonProperty("s")]
	public int Starts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Starts")]
	public int StartsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("t")]
	public int Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Status")]
	public int StatusProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("w")]
	public List<ObscuredInt> Wins
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Wins")]
	public IList<Int32> WinsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataModelProgressCampaign(int status, int starts) { }

	public DataModelProgressCampaign() { }

	public void AddStart() { }

	public void AddWins(int difficult, int count) { }

	private override int BlackDeck.IDataModelProgressCampaign.get_Starts() { }

	private override int BlackDeck.IDataModelProgressCampaign.get_Status() { }

	[CompilerGenerated]
	public List<ObscuredInt> get_Stars() { }

	public IList<Int32> get_StarsProto() { }

	[CompilerGenerated]
	public int get_Starts() { }

	public int get_StartsProto() { }

	[CompilerGenerated]
	public int get_Status() { }

	public int get_StatusProto() { }

	[CompilerGenerated]
	public List<ObscuredInt> get_Wins() { }

	public IList<Int32> get_WinsProto() { }

	public override int GetStars(int difficult) { }

	public override int GetWins(int difficult) { }

	[CompilerGenerated]
	public void set_Stars(List<ObscuredInt> value) { }

	public void set_StarsProto(IList<Int32> value) { }

	[CompilerGenerated]
	public void set_Starts(int value) { }

	public void set_StartsProto(int value) { }

	[CompilerGenerated]
	public void set_Status(int value) { }

	public void set_StatusProto(int value) { }

	[CompilerGenerated]
	public void set_Wins(List<ObscuredInt> value) { }

	public void set_WinsProto(IList<Int32> value) { }

	public void SetCompleted(Difficult difficult) { }

	public void SetStars(int difficult, int stars) { }

}

