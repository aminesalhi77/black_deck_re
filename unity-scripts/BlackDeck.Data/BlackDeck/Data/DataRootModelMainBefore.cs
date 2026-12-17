using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelMainBefore : DataRootModelBase
{
	[JsonProperty("Rank")]
	public ObscuredInt Rank;

	[JsonProperty("UnitsPoolCount")]
	public ObscuredInt UnitsPoolCount;

	[JsonProperty("HeroesPoolCount")]
	public ObscuredInt HeroesPoolCount;

	[JsonProperty("CurrentDailyRewardDay")]
	public ObscuredInt CurrentDailyRewardDay;

	[JsonProperty("PurchasesCount")]
	public ObscuredInt purchasesCount;

	[JsonProperty("GemMineLevel")]
	public ObscuredInt gemMineLevel;

	[JsonProperty("TimeShift")]
	public ObscuredLong TimeShift;

	[JsonProperty("CTS")]
	public ObscuredLong CheatTimeShift;

	[JsonProperty("ServerCheatTimeShift")]
	public ObscuredLong ServerCheatTimeShift;

	[JsonProperty("Resources")]
	public Dictionary<ConfigEnums.ResourceType, ObscuredInt> Resources;

	[JsonProperty("Statistics")]
	public Dictionary<string, ObscuredInt> Statistics;

	[JsonProperty("PricesShiftIndex")]
	public Dictionary<string, ObscuredInt> PricesShiftIndex;

	[JsonProperty("TownHall")]
	public Dictionary<ConfigEnums.FractionType, ObscuredInt> TownHall;

	[JsonProperty("ActivityRewards")]
	public List<DataModelActivityReward> ActivityRewards;

	[JsonProperty("Timers")]
	public DataModelTimersBefore Timers;

	[JsonProperty("Market")]
	public DataModelMarketBefore Market;

	[JsonProperty("FragmentSummon")]
	public DataModelFragmentSummonBefore fragmentSummon;

	[JsonProperty("Fuse")]
	public DataModelFuseBefore Fuse;

	[JsonProperty("Mail")]
	public List<DataModelLetter> letters;

	[JsonProperty("TowerEvent")]
	public DataModelTowerBefore TowerEvent;

	[JsonProperty("ShopPacks")]
	public List<DataModelShopPack> ShopPacks;

	[JsonProperty("slots")]
	public List<DataModelSparringPitSlot> slots;

	[JsonProperty("CompletedBattlePuzzles")]
	public ObscuredInt CompletedBattlePuzzles;

	[JsonProperty("ActiveDays")]
	public Dictionary<int, ObscuredLong> ActiveDays;

	[JsonProperty("Compensations")]
	public List<string> Compensations;

	[JsonProperty("CardLevelCapLevel")]
	public ObscuredInt CardLevelCapLevel;

	[JsonProperty("UnlockFeatures")]
	public Dictionary<ConfigEnums.UnlockFeature, ObscuredBool> UnlockFeatures;

	[JsonProperty("CardUniqCounter")]
	public ObscuredULong CardUniqCounter;

	[JsonProperty("EquipmentUniqCounter")]
	public ObscuredULong EquipmentUniqCounter;

	[JsonProperty("LetterUniqCounter")]
	public ObscuredULong LetterUniqCounter;

	[ProtoMember(1, Name = "Rank")]
	[JsonIgnore]
	public int RankProto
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
	[ProtoMember(2, Name = "UnitsPoolCount")]
	public int UnitsPoolCountProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "HeroesPoolCount")]
	[JsonIgnore]
	public int HeroesPoolCountProto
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
	[ProtoMember(4, Name = "CurrentDailyRewardDay")]
	public int CurrentDailyRewardDayProto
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
	[ProtoMember(5, Name = "purchasesCount")]
	public int purchasesCountProto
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
	[ProtoMember(6, Name = "gemMineLevel")]
	public int gemMineLevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(7, Name = "TimeShift")]
	[JsonIgnore]
	public long TimeShiftProto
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
	[ProtoMember(8, Name = "CheatTimeShift")]
	public long CheatTimeShiftProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "Resources")]
	[JsonIgnore]
	public IDictionary<int, int> ResourcesProto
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
	[ProtoMember(10, Name = "Statistics")]
	public IDictionary<string, int> StatisticsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(11, Name = "PricesShiftIndex")]
	[JsonIgnore]
	public IDictionary<string, int> PricesShiftIndexProto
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
	[ProtoMember(12, Name = "TownHall")]
	public IDictionary<int, int> TownHallProto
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
	[ProtoMember(13, Name = "ActivityRewards")]
	public List<DataModelActivityReward> ActivityRewardsProto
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
	[ProtoMember(14, Name = "Timers")]
	public DataModelTimersBefore TimersProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(15, Name = "Market")]
	[JsonIgnore]
	public DataModelMarketBefore MarketProto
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
	[ProtoMember(16, Name = "fragmentSummon")]
	public DataModelFragmentSummonBefore fragmentSummonProto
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
	[ProtoMember(17, Name = "Fuse")]
	public DataModelFuseBefore FuseProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(18, Name = "letters")]
	[JsonIgnore]
	public List<DataModelLetter> lettersProto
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
	[ProtoMember(19, Name = "TowerEvent")]
	public DataModelTowerBefore TowerEventProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(20, Name = "ShopPacks")]
	[JsonIgnore]
	public List<DataModelShopPack> ShopPacksProto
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
	[ProtoMember(21, Name = "slots")]
	public List<DataModelSparringPitSlot> slotsProto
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
	[ProtoMember(22, Name = "CompletedBattlePuzzles")]
	public int CompletedBattlePuzzlesProto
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
	[ProtoMember(23, Name = "ActiveDays")]
	public IDictionary<int, long> ActiveDaysProto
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
	[ProtoMember(24, Name = "Compensations")]
	public List<string> CompensationsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(25, Name = "ServerCheatTimeShift")]
	[JsonIgnore]
	public long ServerCheatTimeShiftProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(26, Name = "CardLevelCapLevel")]
	[JsonIgnore]
	public int CardLevelCapLevelProto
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
	[ProtoMember(27, Name = "UnlockFeatures")]
	public IDictionary<int, bool> UnlockFeaturesProto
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
	[ProtoMember(28, Name = "CardUniqCounter")]
	public ulong CardUniqCounterProto
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	[ProtoMember(29, Name = "EquipmentUniqCounter")]
	[JsonIgnore]
	public ulong EquipmentUniqCounterProto
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(30, Name = "LetterUniqCounter")]
	public ulong LetterUniqCounterProto
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}
}
