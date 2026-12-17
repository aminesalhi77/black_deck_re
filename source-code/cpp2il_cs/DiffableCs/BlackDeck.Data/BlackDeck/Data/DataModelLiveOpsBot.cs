namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelLiveOpsBot : DataModelBase, ILiveOpsEntity
{
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Avatar>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Rank>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Points>k__BackingField; //Field offset: 0x2C

	[JsonProperty("a")]
	public internal string Avatar
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Avatar")]
	public string AvatarProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.ILiveOpsEntity.Avatar
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.ILiveOpsEntity.Id
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.ILiveOpsEntity.Name
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.ILiveOpsEntity.Position
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.ILiveOpsEntity.Rank
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.ILiveOpsEntity.Score
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.ILiveOpsEntity.Subscription
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override long BlackDeck.ILiveOpsEntity.UpdateTime
	{
		private get { } //Length: 8
	}

	[JsonProperty("id")]
	public internal string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Id")]
	public string IdProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("n")]
	public internal string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Name")]
	public string NameProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("p")]
	public internal int Points
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonProperty("r")]
	public internal int Rank
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Rank")]
	public int RankProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "Points")]
	public int ScoreProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelLiveOpsBot() { }

	private override string BlackDeck.ILiveOpsEntity.get_Avatar() { }

	private override string BlackDeck.ILiveOpsEntity.get_Id() { }

	private override string BlackDeck.ILiveOpsEntity.get_Name() { }

	private override int BlackDeck.ILiveOpsEntity.get_Position() { }

	private override int BlackDeck.ILiveOpsEntity.get_Rank() { }

	private override int BlackDeck.ILiveOpsEntity.get_Score() { }

	private override bool BlackDeck.ILiveOpsEntity.get_Subscription() { }

	private override long BlackDeck.ILiveOpsEntity.get_UpdateTime() { }

	[CompilerGenerated]
	public string get_Avatar() { }

	public string get_AvatarProto() { }

	[CompilerGenerated]
	public string get_Id() { }

	public string get_IdProto() { }

	[CompilerGenerated]
	public string get_Name() { }

	public string get_NameProto() { }

	[CompilerGenerated]
	public int get_Points() { }

	[CompilerGenerated]
	public int get_Rank() { }

	public int get_RankProto() { }

	public int get_ScoreProto() { }

	[CompilerGenerated]
	internal void set_Avatar(string value) { }

	public void set_AvatarProto(string value) { }

	[CompilerGenerated]
	internal void set_Id(string value) { }

	public void set_IdProto(string value) { }

	[CompilerGenerated]
	internal void set_Name(string value) { }

	public void set_NameProto(string value) { }

	[CompilerGenerated]
	internal void set_Points(int value) { }

	[CompilerGenerated]
	internal void set_Rank(int value) { }

	public void set_RankProto(int value) { }

	public void set_ScoreProto(int value) { }

}

