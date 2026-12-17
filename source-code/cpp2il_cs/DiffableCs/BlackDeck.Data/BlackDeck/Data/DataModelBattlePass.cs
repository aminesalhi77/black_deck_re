namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelBattlePass : DataModelBase, IDataModelBattlePass
{
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredLong <AdWatchedTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsTournamentAlert>k__BackingField; //Field offset: 0x40

	[JsonProperty("t")]
	public internal ObscuredLong AdWatchedTime
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		internal set { } //Length: 24
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "AdWatchedTime")]
	public long AdWatchedTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	private override long BlackDeck.IDataModelBattlePass.AdWatchedTime
	{
		private get { } //Length: 52
	}

	private override string BlackDeck.IDataModelBattlePass.Id
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IDataModelBattlePass.IsTournamentAlert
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

	[JsonProperty("a")]
	public internal bool IsTournamentAlert
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "IsTournamentAlert")]
	public bool IsTournamentAlertProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public DataModelBattlePass() { }

	private override long BlackDeck.IDataModelBattlePass.get_AdWatchedTime() { }

	private override string BlackDeck.IDataModelBattlePass.get_Id() { }

	private override bool BlackDeck.IDataModelBattlePass.get_IsTournamentAlert() { }

	[CompilerGenerated]
	public ObscuredLong get_AdWatchedTime() { }

	public long get_AdWatchedTimeProto() { }

	[CompilerGenerated]
	public string get_Id() { }

	public string get_IdProto() { }

	[CompilerGenerated]
	public bool get_IsTournamentAlert() { }

	public bool get_IsTournamentAlertProto() { }

	[CompilerGenerated]
	internal void set_AdWatchedTime(ObscuredLong value) { }

	public void set_AdWatchedTimeProto(long value) { }

	[CompilerGenerated]
	internal void set_Id(string value) { }

	public void set_IdProto(string value) { }

	[CompilerGenerated]
	internal void set_IsTournamentAlert(bool value) { }

	public void set_IsTournamentAlertProto(bool value) { }

}

