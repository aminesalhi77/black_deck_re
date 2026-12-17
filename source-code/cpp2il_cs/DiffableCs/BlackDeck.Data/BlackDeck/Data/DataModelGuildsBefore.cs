namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelGuildsBefore : DataModelBase
{
	[JsonProperty("ifg")]
	internal ObscuredBool isFirstGuild; //Field offset: 0x10
	[JsonProperty("gi")]
	internal ObscuredString guildId; //Field offset: 0x20
	[JsonProperty("gr")]
	internal GuildRole guildRole; //Field offset: 0x28
	[JsonProperty("ilsa")]
	internal ObscuredBool isLegendarySundayActive; //Field offset: 0x2C
	[JsonProperty("issjp")]
	internal ObscuredBool isShowJoinedPopUp; //Field offset: 0x38
	[JsonProperty("isskp")]
	internal ObscuredBool isShowKickedPopUp; //Field offset: 0x44
	[JsonProperty("fhmi")]
	internal ObscuredString fragmentHelpMessageId; //Field offset: 0x50
	[JsonProperty("fhci")]
	internal ObscuredString fragmentHelpCardId; //Field offset: 0x58
	[JsonProperty("fdt")]
	internal ObscuredLong fragmentDonateTime; //Field offset: 0x60
	[JsonProperty("fht")]
	internal ObscuredLong fragmentHelpTime; //Field offset: 0x88
	[JsonProperty("fhto")]
	internal ObscuredLong fragmentHelpTimeOut; //Field offset: 0xB0
	[JsonProperty("fhd")]
	internal Dictionary<String, Int32> fragmentHelpDonation; //Field offset: 0xD8
	[JsonProperty("fohd2")]
	internal Dictionary<String, DataModelGuildDonation> fragmentOfflineHelpDonation; //Field offset: 0xE0
	[JsonProperty("gsl")]
	internal Dictionary<String, Int32> guildShopLimits; //Field offset: 0xE8
	[JsonProperty("gsts")]
	internal Dictionary<String, Int64> guildShopTimerSlots; //Field offset: 0xF0
	[JsonProperty("gstsa")]
	internal ObscuredInt guildShopTimerSlotsAlert; //Field offset: 0xF8
	[JsonProperty("igsa")]
	internal ObscuredBool isGuildShopAlert; //Field offset: 0x10C
	[JsonProperty("gl")]
	internal ObscuredInt guildLevel; //Field offset: 0x118
	[JsonProperty("jgl")]
	internal ObscuredInt joinGuildLevel; //Field offset: 0x12C
	[JsonProperty("gb")]
	internal DataModelGuildBossesBefore guildBosses; //Field offset: 0x140
	[JsonProperty("gw")]
	internal DataModelGuildWarsBefore guildWars; //Field offset: 0x148
	[JsonProperty("iqna")]
	internal ObscuredBool isQuestsNewAlert; //Field offset: 0x150

	[JsonIgnore]
	[ProtoMember(9, Name = "fragmentDonateTime")]
	public long fragmentDonateTimeProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "fragmentHelpCardId")]
	public string fragmentHelpCardIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(12, Name = "fragmentHelpDonation")]
	public Dictionary<String, Int32> fragmentHelpDonationProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "fragmentHelpMessageId")]
	public string fragmentHelpMessageIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "fragmentHelpTimeOut")]
	public long fragmentHelpTimeOutProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "fragmentHelpTime")]
	public long fragmentHelpTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "fragmentOfflineHelpDonation")]
	public Dictionary<String, DataModelGuildDonation> fragmentOfflineHelpDonationProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(20, Name = "guildBosses")]
	public DataModelGuildBossesBefore guildBossesProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "guildId")]
	public string guildIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(18, Name = "guildLevel")]
	public int guildLevelProto
	{
		 get { } //Length: 52
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "guildRole")]
	public int guildRoleProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(14, Name = "guildShopLimits")]
	public Dictionary<String, Int32> guildShopLimitsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(16, Name = "guildShopTimerSlotsAlert")]
	public int guildShopTimerSlotsAlertProto
	{
		 get { } //Length: 52
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(15, Name = "guildShopTimerSlots")]
	public Dictionary<String, Int64> guildShopTimerSlotsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(21, Name = "guildWars")]
	public DataModelGuildWarsBefore guildWarsProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "isFirstGuild")]
	public bool isFirstGuildProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(17, Name = "isGuildShopAlert")]
	public bool isGuildShopAlertProto
	{
		 get { } //Length: 20
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "isLegendarySundayActive")]
	public bool isLegendarySundayActiveProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(22, Name = "isQuestsNewAlert")]
	public bool isQuestsNewAlertProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "isShowJoinedPopUp")]
	public bool isShowJoinedPopUpProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "isShowKickedPopUp")]
	public bool isShowKickedPopUpProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(19, Name = "joinGuildLevel")]
	public int joinGuildLevelProto
	{
		 get { } //Length: 52
		 set { } //Length: 68
	}

	public DataModelGuildsBefore() { }

	public long get_fragmentDonateTimeProto() { }

	public string get_fragmentHelpCardIdProto() { }

	public Dictionary<String, Int32> get_fragmentHelpDonationProto() { }

	public string get_fragmentHelpMessageIdProto() { }

	public long get_fragmentHelpTimeOutProto() { }

	public long get_fragmentHelpTimeProto() { }

	public Dictionary<String, DataModelGuildDonation> get_fragmentOfflineHelpDonationProto() { }

	public DataModelGuildBossesBefore get_guildBossesProto() { }

	public string get_guildIdProto() { }

	public int get_guildLevelProto() { }

	public int get_guildRoleProto() { }

	public Dictionary<String, Int32> get_guildShopLimitsProto() { }

	public int get_guildShopTimerSlotsAlertProto() { }

	public Dictionary<String, Int64> get_guildShopTimerSlotsProto() { }

	public DataModelGuildWarsBefore get_guildWarsProto() { }

	public bool get_isFirstGuildProto() { }

	public bool get_isGuildShopAlertProto() { }

	public bool get_isLegendarySundayActiveProto() { }

	public bool get_isQuestsNewAlertProto() { }

	public bool get_isShowJoinedPopUpProto() { }

	public bool get_isShowKickedPopUpProto() { }

	public int get_joinGuildLevelProto() { }

	public void set_fragmentDonateTimeProto(long value) { }

	public void set_fragmentHelpCardIdProto(string value) { }

	public void set_fragmentHelpDonationProto(Dictionary<String, Int32> value) { }

	public void set_fragmentHelpMessageIdProto(string value) { }

	public void set_fragmentHelpTimeOutProto(long value) { }

	public void set_fragmentHelpTimeProto(long value) { }

	public void set_fragmentOfflineHelpDonationProto(Dictionary<String, DataModelGuildDonation> value) { }

	public void set_guildBossesProto(DataModelGuildBossesBefore value) { }

	public void set_guildIdProto(string value) { }

	public void set_guildLevelProto(int value) { }

	public void set_guildRoleProto(int value) { }

	public void set_guildShopLimitsProto(Dictionary<String, Int32> value) { }

	public void set_guildShopTimerSlotsAlertProto(int value) { }

	public void set_guildShopTimerSlotsProto(Dictionary<String, Int64> value) { }

	public void set_guildWarsProto(DataModelGuildWarsBefore value) { }

	public void set_isFirstGuildProto(bool value) { }

	public void set_isGuildShopAlertProto(bool value) { }

	public void set_isLegendarySundayActiveProto(bool value) { }

	public void set_isQuestsNewAlertProto(bool value) { }

	public void set_isShowJoinedPopUpProto(bool value) { }

	public void set_isShowKickedPopUpProto(bool value) { }

	public void set_joinGuildLevelProto(int value) { }

}

