using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataRootModelMain
{
	[JsonProperty("Rank")]
	public int Rank;

	[JsonProperty("UnitsPoolCount")]
	public int UnitsPoolCount;

	[JsonProperty("HeroesPoolCount")]
	public int HeroesPoolCount;

	[JsonProperty("CurrentDailyRewardDay")]
	public int CurrentDailyRewardDay;

	[JsonProperty("PurchasesCount")]
	public int purchasesCount;

	[JsonProperty("GemMineLevel")]
	public int gemMineLevel;

	[JsonProperty("TimeShift")]
	public long TimeShift;

	[JsonProperty("CTS")]
	public long CheatTimeShift;

	[JsonProperty("Resources")]
	public Dictionary<ConfigEnums.ResourceType, int> Resources;

	[JsonProperty("Statistics")]
	public Dictionary<string, int> Statistics;

	[JsonProperty("PricesShiftIndex")]
	public Dictionary<string, int> PricesShiftIndex;

	[JsonProperty("TownHall")]
	public Dictionary<ConfigEnums.FractionType, int> TownHall;

	[JsonProperty("ActivityRewards")]
	public List<DataModelActivityReward> ActivityRewards;

	[JsonProperty("Timers")]
	public DataModelTimers Timers;

	[JsonProperty("Market")]
	public DataModelMarket Market;

	[JsonProperty("FragmentSummon")]
	public DataModelFragmentSummon fragmentSummon;

	[JsonProperty("Fuse")]
	public DataModelFuse Fuse;

	[JsonProperty("Mail")]
	public List<DataModelLetter> letters;

	[JsonProperty("TowerEvent")]
	public DataModelTower TowerEvent;

	[JsonProperty("ShopPacks")]
	public List<DataModelShopPack> ShopPacks;

	[JsonProperty("slots")]
	public List<DataModelSparringPitSlot> slots;

	[JsonProperty("CompletedBattlePuzzles")]
	public int CompletedBattlePuzzles;
}
