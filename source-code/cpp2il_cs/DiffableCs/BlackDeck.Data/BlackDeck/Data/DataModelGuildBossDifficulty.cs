namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelGuildBossDifficulty : DataModelBase, IDataModelGuildBossDifficulty
{
	[JsonProperty("d")]
	internal ObscuredLong damage; //Field offset: 0x10
	[JsonProperty("c")]
	internal List<DataModelGuildBossChest> chests; //Field offset: 0x38

	[JsonIgnore]
	private override IReadOnlyList<IDataModelGuildBossChest> BlackDeck.IDataModelGuildBossDifficulty.Chests
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelGuildBossDifficulty.Damage
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "chests")]
	public List<DataModelGuildBossChest> chestsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "damage")]
	public long damageProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	public DataModelGuildBossDifficulty() { }

	private override IReadOnlyList<IDataModelGuildBossChest> BlackDeck.IDataModelGuildBossDifficulty.get_Chests() { }

	private override long BlackDeck.IDataModelGuildBossDifficulty.get_Damage() { }

	public List<DataModelGuildBossChest> get_chestsProto() { }

	public long get_damageProto() { }

	public void set_chestsProto(List<DataModelGuildBossChest> value) { }

	public void set_damageProto(long value) { }

}

