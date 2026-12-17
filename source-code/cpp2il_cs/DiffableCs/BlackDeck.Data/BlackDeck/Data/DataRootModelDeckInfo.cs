namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelDeckInfo : DataRootModelBase
{
	[JsonProperty("UnitsPoolCount")]
	public ObscuredInt UnitsPoolCount; //Field offset: 0x10
	[JsonProperty("HeroesPoolCount")]
	public ObscuredInt HeroesPoolCount; //Field offset: 0x24
	[JsonProperty("CardLevelCapLevel")]
	public ObscuredInt CardLevelCapLevel; //Field offset: 0x38
	[JsonProperty("FavoritesCards")]
	public List<String> FavoritesCards; //Field offset: 0x50
	[JsonProperty("HistoricalDeckPower")]
	public ObscuredInt HistoricalDeckPower; //Field offset: 0x58

	[JsonIgnore]
	[ProtoMember(3, Name = "CardLevelCapLevel")]
	public int CardLevelCapLevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "FavoritesCards")]
	public List<String> FavoritesCardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "HeroesPoolCount")]
	public int HeroesPoolCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "HistoricalDeckPower")]
	public int HistoricalDeckPowerProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "UnitsPoolCount")]
	public int UnitsPoolCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	public DataRootModelDeckInfo() { }

	public int get_CardLevelCapLevelProto() { }

	public List<String> get_FavoritesCardsProto() { }

	public int get_HeroesPoolCountProto() { }

	public int get_HistoricalDeckPowerProto() { }

	public int get_UnitsPoolCountProto() { }

	public void set_CardLevelCapLevelProto(int value) { }

	public void set_FavoritesCardsProto(List<String> value) { }

	public void set_HeroesPoolCountProto(int value) { }

	public void set_HistoricalDeckPowerProto(int value) { }

	public void set_UnitsPoolCountProto(int value) { }

}

