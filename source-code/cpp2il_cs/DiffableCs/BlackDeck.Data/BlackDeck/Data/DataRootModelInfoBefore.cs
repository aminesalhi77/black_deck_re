namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelInfoBefore : DataRootModelBase
{
	[JsonProperty("PlayerID")]
	public string PlayerID; //Field offset: 0x10
	[JsonProperty("PlayerName")]
	public string PlayerName; //Field offset: 0x18
	[JsonProperty("IsNameChanged")]
	public bool IsNameChanged; //Field offset: 0x20
	[JsonProperty("IsAvatarChanged")]
	public bool IsAvatarChanged; //Field offset: 0x21
	[JsonProperty("AvatarIndex")]
	public ObscuredInt AvatarIndex; //Field offset: 0x24
	[JsonProperty("IsBetaTest")]
	public ObscuredBool IsBetaTest; //Field offset: 0x38
	[JsonProperty("bn")]
	public Dictionary<Int32, Int32> BuildNumber; //Field offset: 0x48
	[JsonProperty("HistoricalDeckPower")]
	public ObscuredInt HistoricalDeckPower; //Field offset: 0x50
	[JsonProperty("Decks")]
	public DataModelDecksBefore Decks; //Field offset: 0x68
	[JsonProperty("Stages")]
	public Dictionary<String, Boolean> Stages; //Field offset: 0x70
	[JsonProperty("FavoritesCards")]
	public List<String> FavoritesCards; //Field offset: 0x78
	[JsonProperty("NeedShowWindow")]
	public Dictionary<LockFeature, Boolean> NeedShowWindow; //Field offset: 0x80
	[JsonProperty("Guilds")]
	public DataModelGuildsBefore Guilds; //Field offset: 0x88
	[JsonProperty("GuildsLevelRewards")]
	public Dictionary<Int32, Boolean> GuildsLevelRewards; //Field offset: 0x90
	[JsonProperty("AvailableAvatars")]
	public List<ObscuredInt> AvailableAvatars; //Field offset: 0x98
	[JsonProperty("SubscriptionId")]
	public ObscuredString SubscriptionId; //Field offset: 0xA0
	[JsonProperty("SubscriptionRewardTime")]
	public ObscuredLong SubscriptionRewardTime; //Field offset: 0xA8
	[JsonProperty("Gods")]
	public DataModelGodsBefore Gods; //Field offset: 0xD0
	[JsonProperty("JoinVersion")]
	public string JoinVersion; //Field offset: 0xD8
	[JsonProperty("PlayerIdHistory")]
	public List<String> PlayerIdHistory; //Field offset: 0xE0

	[JsonIgnore]
	[ProtoMember(15, Name = "AvailableAvatars")]
	public IList<Int32> AvailableAvatarsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "AvatarIndex")]
	public int AvatarIndexProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "BuildNumber")]
	public Dictionary<Int32, Int32> BuildNumberProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "Decks")]
	public DataModelDecksBefore DecksProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "FavoritesCards")]
	public List<String> FavoritesCardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(19, Name = "Gods")]
	public DataModelGodsBefore GodsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(14, Name = "GuildsLevelRewards")]
	public Dictionary<Int32, Boolean> GuildsLevelRewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "Guilds")]
	public DataModelGuildsBefore GuildsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "HistoricalDeckPower")]
	public int HistoricalDeckPowerProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "IsAvatarChanged")]
	public bool IsAvatarChangedProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "IsBetaTest")]
	public bool IsBetaTestProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "IsNameChanged")]
	public bool IsNameChangedProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(18, Name = "JoinVersion")]
	public string JoinVersionProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(12, Name = "NeedShowWindow")]
	public IDictionary<Int32, Boolean> NeedShowWindowProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(20, Name = "PlayerIdHistory")]
	public List<String> PlayerIdHistoryProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "PlayerID")]
	public string PlayerIDProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "PlayerName")]
	public string PlayerNameProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "Stages")]
	public Dictionary<String, Boolean> StagesProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(16, Name = "SubscriptionId")]
	public string SubscriptionIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(17, Name = "SubscriptionRewardTime")]
	public long SubscriptionRewardTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	public DataRootModelInfoBefore() { }

	public IList<Int32> get_AvailableAvatarsProto() { }

	public int get_AvatarIndexProto() { }

	public Dictionary<Int32, Int32> get_BuildNumberProto() { }

	public DataModelDecksBefore get_DecksProto() { }

	public List<String> get_FavoritesCardsProto() { }

	public DataModelGodsBefore get_GodsProto() { }

	public Dictionary<Int32, Boolean> get_GuildsLevelRewardsProto() { }

	public DataModelGuildsBefore get_GuildsProto() { }

	public int get_HistoricalDeckPowerProto() { }

	public bool get_IsAvatarChangedProto() { }

	public bool get_IsBetaTestProto() { }

	public bool get_IsNameChangedProto() { }

	public string get_JoinVersionProto() { }

	public IDictionary<Int32, Boolean> get_NeedShowWindowProto() { }

	public List<String> get_PlayerIdHistoryProto() { }

	public string get_PlayerIDProto() { }

	public string get_PlayerNameProto() { }

	public Dictionary<String, Boolean> get_StagesProto() { }

	public string get_SubscriptionIdProto() { }

	public long get_SubscriptionRewardTimeProto() { }

	public void set_AvailableAvatarsProto(IList<Int32> value) { }

	public void set_AvatarIndexProto(int value) { }

	public void set_BuildNumberProto(Dictionary<Int32, Int32> value) { }

	public void set_DecksProto(DataModelDecksBefore value) { }

	public void set_FavoritesCardsProto(List<String> value) { }

	public void set_GodsProto(DataModelGodsBefore value) { }

	public void set_GuildsLevelRewardsProto(Dictionary<Int32, Boolean> value) { }

	public void set_GuildsProto(DataModelGuildsBefore value) { }

	public void set_HistoricalDeckPowerProto(int value) { }

	public void set_IsAvatarChangedProto(bool value) { }

	public void set_IsBetaTestProto(bool value) { }

	public void set_IsNameChangedProto(bool value) { }

	public void set_JoinVersionProto(string value) { }

	public void set_NeedShowWindowProto(IDictionary<Int32, Boolean> value) { }

	public void set_PlayerIdHistoryProto(List<String> value) { }

	public void set_PlayerIDProto(string value) { }

	public void set_PlayerNameProto(string value) { }

	public void set_StagesProto(Dictionary<String, Boolean> value) { }

	public void set_SubscriptionIdProto(string value) { }

	public void set_SubscriptionRewardTimeProto(long value) { }

}

