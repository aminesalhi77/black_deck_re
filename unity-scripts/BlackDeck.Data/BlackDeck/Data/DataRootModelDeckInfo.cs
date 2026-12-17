using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelDeckInfo : DataRootModelBase
{
	[JsonProperty("UnitsPoolCount")]
	public ObscuredInt UnitsPoolCount;

	[JsonProperty("HeroesPoolCount")]
	public ObscuredInt HeroesPoolCount;

	[JsonProperty("CardLevelCapLevel")]
	public ObscuredInt CardLevelCapLevel;

	[JsonProperty("FavoritesCards")]
	public List<string> FavoritesCards;

	[JsonProperty("HistoricalDeckPower")]
	public ObscuredInt HistoricalDeckPower;

	[JsonIgnore]
	[ProtoMember(1, Name = "UnitsPoolCount")]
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

	[ProtoMember(2, Name = "HeroesPoolCount")]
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

	[ProtoMember(3, Name = "CardLevelCapLevel")]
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
	[ProtoMember(4, Name = "FavoritesCards")]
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

	[ProtoMember(5, Name = "HistoricalDeckPower")]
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
}
