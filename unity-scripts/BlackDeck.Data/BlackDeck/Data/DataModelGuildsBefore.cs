using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelGuildsBefore : DataModelBase
{
	[JsonProperty("ifg")]
	internal ObscuredBool isFirstGuild;

	[JsonProperty("gi")]
	internal ObscuredString guildId;

	[JsonProperty("gr")]
	internal GuildRole guildRole;

	[JsonProperty("ilsa")]
	internal ObscuredBool isLegendarySundayActive;

	[JsonProperty("issjp")]
	internal ObscuredBool isShowJoinedPopUp;

	[JsonProperty("isskp")]
	internal ObscuredBool isShowKickedPopUp;

	[JsonProperty("fhmi")]
	internal ObscuredString fragmentHelpMessageId;

	[JsonProperty("fhci")]
	internal ObscuredString fragmentHelpCardId;

	[JsonProperty("fdt")]
	internal ObscuredLong fragmentDonateTime;

	[JsonProperty("fht")]
	internal ObscuredLong fragmentHelpTime;

	[JsonProperty("fhto")]
	internal ObscuredLong fragmentHelpTimeOut;

	[JsonProperty("fhd")]
	internal Dictionary<string, int> fragmentHelpDonation;

	[JsonProperty("fohd2")]
	internal Dictionary<string, DataModelGuildDonation> fragmentOfflineHelpDonation;

	[JsonProperty("gsl")]
	internal Dictionary<string, int> guildShopLimits;

	[JsonProperty("gsts")]
	internal Dictionary<string, long> guildShopTimerSlots;

	[JsonProperty("gstsa")]
	internal ObscuredInt guildShopTimerSlotsAlert;

	[JsonProperty("igsa")]
	internal ObscuredBool isGuildShopAlert;

	[JsonProperty("gl")]
	internal ObscuredInt guildLevel;

	[JsonProperty("jgl")]
	internal ObscuredInt joinGuildLevel;

	[JsonProperty("gb")]
	internal DataModelGuildBossesBefore guildBosses;

	[JsonProperty("gw")]
	internal DataModelGuildWarsBefore guildWars;

	[JsonProperty("iqna")]
	internal ObscuredBool isQuestsNewAlert;

	[ProtoMember(1, Name = "isFirstGuild")]
	[JsonIgnore]
	public bool isFirstGuildProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "guildId")]
	public string guildIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "guildRole")]
	public int guildRoleProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "isLegendarySundayActive")]
	[JsonIgnore]
	public bool isLegendarySundayActiveProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "isShowJoinedPopUp")]
	[JsonIgnore]
	public bool isShowJoinedPopUpProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "isShowKickedPopUp")]
	[JsonIgnore]
	public bool isShowKickedPopUpProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "fragmentHelpMessageId")]
	public string fragmentHelpMessageIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "fragmentHelpCardId")]
	public string fragmentHelpCardIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "fragmentDonateTime")]
	public long fragmentDonateTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(10, Name = "fragmentHelpTime")]
	[JsonIgnore]
	public long fragmentHelpTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "fragmentHelpTimeOut")]
	public long fragmentHelpTimeOutProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(12, Name = "fragmentHelpDonation")]
	[JsonIgnore]
	public Dictionary<string, int> fragmentHelpDonationProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "fragmentOfflineHelpDonation")]
	public Dictionary<string, DataModelGuildDonation> fragmentOfflineHelpDonationProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(14, Name = "guildShopLimits")]
	public Dictionary<string, int> guildShopLimitsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(15, Name = "guildShopTimerSlots")]
	[JsonIgnore]
	public Dictionary<string, long> guildShopTimerSlotsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(16, Name = "guildShopTimerSlotsAlert")]
	[JsonIgnore]
	public int guildShopTimerSlotsAlertProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(17, Name = "isGuildShopAlert")]
	public bool isGuildShopAlertProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(18, Name = "guildLevel")]
	public int guildLevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(19, Name = "joinGuildLevel")]
	[JsonIgnore]
	public int joinGuildLevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(20, Name = "guildBosses")]
	[JsonIgnore]
	public DataModelGuildBossesBefore guildBossesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(21, Name = "guildWars")]
	public DataModelGuildWarsBefore guildWarsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(22, Name = "isQuestsNewAlert")]
	[JsonIgnore]
	public bool isQuestsNewAlertProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}
