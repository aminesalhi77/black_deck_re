using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelInfoBefore : DataRootModelBase
{
	[JsonProperty("PlayerID")]
	public string PlayerID;

	[JsonProperty("PlayerName")]
	public string PlayerName;

	[JsonProperty("IsNameChanged")]
	public bool IsNameChanged;

	[JsonProperty("IsAvatarChanged")]
	public bool IsAvatarChanged;

	[JsonProperty("AvatarIndex")]
	public ObscuredInt AvatarIndex;

	[JsonProperty("IsBetaTest")]
	public ObscuredBool IsBetaTest;

	[JsonProperty("bn")]
	public Dictionary<int, int> BuildNumber;

	[JsonProperty("HistoricalDeckPower")]
	public ObscuredInt HistoricalDeckPower;

	[JsonProperty("Decks")]
	public DataModelDecksBefore Decks;

	[JsonProperty("Stages")]
	public Dictionary<string, bool> Stages;

	[JsonProperty("FavoritesCards")]
	public List<string> FavoritesCards;

	[JsonProperty("NeedShowWindow")]
	public Dictionary<ConfigEnums.LockFeature, bool> NeedShowWindow;

	[JsonProperty("Guilds")]
	public DataModelGuildsBefore Guilds;

	[JsonProperty("GuildsLevelRewards")]
	public Dictionary<int, bool> GuildsLevelRewards;

	[JsonProperty("AvailableAvatars")]
	public List<ObscuredInt> AvailableAvatars;

	[JsonProperty("SubscriptionId")]
	public ObscuredString SubscriptionId;

	[JsonProperty("SubscriptionRewardTime")]
	public ObscuredLong SubscriptionRewardTime;

	[JsonProperty("Gods")]
	public DataModelGodsBefore Gods;

	[JsonProperty("JoinVersion")]
	public string JoinVersion;

	[JsonProperty("PlayerIdHistory")]
	public List<string> PlayerIdHistory;

	[JsonIgnore]
	[ProtoMember(1, Name = "PlayerID")]
	public string PlayerIDProto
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
	[ProtoMember(2, Name = "PlayerName")]
	public string PlayerNameProto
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
	[ProtoMember(3, Name = "IsNameChanged")]
	public bool IsNameChangedProto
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
	[ProtoMember(4, Name = "IsAvatarChanged")]
	public bool IsAvatarChangedProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "AvatarIndex")]
	[JsonIgnore]
	public int AvatarIndexProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "IsBetaTest")]
	[JsonIgnore]
	public bool IsBetaTestProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(7, Name = "BuildNumber")]
	[JsonIgnore]
	public Dictionary<int, int> BuildNumberProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(8, Name = "HistoricalDeckPower")]
	[JsonIgnore]
	public int HistoricalDeckPowerProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "Decks")]
	[JsonIgnore]
	public DataModelDecksBefore DecksProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(10, Name = "Stages")]
	[JsonIgnore]
	public Dictionary<string, bool> StagesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(11, Name = "FavoritesCards")]
	[JsonIgnore]
	public List<string> FavoritesCardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(12, Name = "NeedShowWindow")]
	[JsonIgnore]
	public IDictionary<int, bool> NeedShowWindowProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(13, Name = "Guilds")]
	[JsonIgnore]
	public DataModelGuildsBefore GuildsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(14, Name = "GuildsLevelRewards")]
	[JsonIgnore]
	public Dictionary<int, bool> GuildsLevelRewardsProto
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
	[ProtoMember(15, Name = "AvailableAvatars")]
	public IList<int> AvailableAvatarsProto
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
	[ProtoMember(16, Name = "SubscriptionId")]
	public string SubscriptionIdProto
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
	[ProtoMember(17, Name = "SubscriptionRewardTime")]
	public long SubscriptionRewardTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(18, Name = "JoinVersion")]
	[JsonIgnore]
	public string JoinVersionProto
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
	[ProtoMember(19, Name = "Gods")]
	public DataModelGodsBefore GodsProto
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
	[ProtoMember(20, Name = "PlayerIdHistory")]
	public List<string> PlayerIdHistoryProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
