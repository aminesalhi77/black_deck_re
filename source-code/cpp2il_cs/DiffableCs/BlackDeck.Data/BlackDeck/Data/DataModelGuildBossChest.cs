namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelGuildBossChest : DataModelBase, IDataModelGuildBossChest
{
	[JsonProperty("c")]
	internal ObscuredString chest; //Field offset: 0x10
	[JsonProperty("d")]
	internal ObscuredInt damage; //Field offset: 0x18
	[JsonProperty("r")]
	internal GuildBossChestRewardType rewardType; //Field offset: 0x2C

	[JsonIgnore]
	private override string BlackDeck.IDataModelGuildBossChest.Chest
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuildBossChest.Damage
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override GuildBossChestRewardType BlackDeck.IDataModelGuildBossChest.RewardType
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "chest")]
	public string chestProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "damage")]
	public int damageProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "rewardType")]
	public int rewardTypeProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelGuildBossChest() { }

	internal DataModelGuildBossChest(string chest, int damage, GuildBossChestRewardType rewardType) { }

	private override string BlackDeck.IDataModelGuildBossChest.get_Chest() { }

	private override int BlackDeck.IDataModelGuildBossChest.get_Damage() { }

	private override GuildBossChestRewardType BlackDeck.IDataModelGuildBossChest.get_RewardType() { }

	public string get_chestProto() { }

	public int get_damageProto() { }

	public int get_rewardTypeProto() { }

	public void set_chestProto(string value) { }

	public void set_damageProto(int value) { }

	public void set_rewardTypeProto(int value) { }

}

