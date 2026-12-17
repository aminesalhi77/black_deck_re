namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelGuildBoss : DataModelBase, IDataModelGuildBoss
{
	[JsonProperty("r")]
	internal ObscuredInt revision; //Field offset: 0x10
	[JsonProperty("ia")]
	internal ObscuredBool isActive; //Field offset: 0x24
	[JsonProperty("d")]
	internal Dictionary<GuildBossDifficulty, DataModelGuildBossDifficulty> difficulties; //Field offset: 0x30
	[JsonProperty("op")]
	internal GuildBossDifficulty openDifficulty; //Field offset: 0x38

	[JsonIgnore]
	private override IReadOnlyDictionary<GuildBossDifficulty, IDataModelGuildBossDifficulty> BlackDeck.IDataModelGuildBoss.Difficulties
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuildBoss.IsActive
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override GuildBossDifficulty BlackDeck.IDataModelGuildBoss.OpenDifficulty
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuildBoss.Revision
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "difficulties")]
	public IDictionary<Int32, DataModelGuildBossDifficulty> difficultiesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "isActive")]
	public bool isActiveProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "openDifficulty")]
	public int openDifficultyProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "revision")]
	public int revisionProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelGuildBoss() { }

	internal DataModelGuildBoss(int revision, bool isActive) { }

	private override IReadOnlyDictionary<GuildBossDifficulty, IDataModelGuildBossDifficulty> BlackDeck.IDataModelGuildBoss.get_Difficulties() { }

	private override bool BlackDeck.IDataModelGuildBoss.get_IsActive() { }

	private override GuildBossDifficulty BlackDeck.IDataModelGuildBoss.get_OpenDifficulty() { }

	private override int BlackDeck.IDataModelGuildBoss.get_Revision() { }

	public IDictionary<Int32, DataModelGuildBossDifficulty> get_difficultiesProto() { }

	public bool get_isActiveProto() { }

	public int get_openDifficultyProto() { }

	public int get_revisionProto() { }

	public void set_difficultiesProto(IDictionary<Int32, DataModelGuildBossDifficulty> value) { }

	public void set_isActiveProto(bool value) { }

	public void set_openDifficultyProto(int value) { }

	public void set_revisionProto(int value) { }

}

