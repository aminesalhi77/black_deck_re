namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelGuildBosses : DataRootModelBase, IDataModelGuildBosses
{
	[JsonProperty("b")]
	internal Dictionary<GuildBossType, DataModelGuildBoss> bosses; //Field offset: 0x10
	[JsonProperty("uc")]
	internal List<ObscuredString> usedCards; //Field offset: 0x18
	[JsonProperty("ius")]
	internal ObscuredBool isUnlockedShow; //Field offset: 0x20
	[JsonProperty("ia")]
	internal ObscuredBool isAlert; //Field offset: 0x2C

	[JsonIgnore]
	private override IReadOnlyDictionary<GuildBossType, IDataModelGuildBoss> BlackDeck.IDataModelGuildBosses.Bosses
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuildBosses.IsAlert
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuildBosses.IsUnlockedShow
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override IReadOnlyList<String> BlackDeck.IDataModelGuildBosses.UsedCards
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "bosses")]
	public IDictionary<Int32, DataModelGuildBoss> bossesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "isAlert")]
	public bool isAlertProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "isUnlockedShow")]
	public bool isUnlockedShowProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "usedCards")]
	public IList<String> usedCardsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataRootModelGuildBosses() { }

	private override IReadOnlyDictionary<GuildBossType, IDataModelGuildBoss> BlackDeck.IDataModelGuildBosses.get_Bosses() { }

	private override bool BlackDeck.IDataModelGuildBosses.get_IsAlert() { }

	private override bool BlackDeck.IDataModelGuildBosses.get_IsUnlockedShow() { }

	private override IReadOnlyList<String> BlackDeck.IDataModelGuildBosses.get_UsedCards() { }

	public IDictionary<Int32, DataModelGuildBoss> get_bossesProto() { }

	public bool get_isAlertProto() { }

	public bool get_isUnlockedShowProto() { }

	public IList<String> get_usedCardsProto() { }

	public void set_bossesProto(IDictionary<Int32, DataModelGuildBoss> value) { }

	public void set_isAlertProto(bool value) { }

	public void set_isUnlockedShowProto(bool value) { }

	public void set_usedCardsProto(IList<String> value) { }

}

