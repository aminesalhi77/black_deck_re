using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelGods : DataRootModelBase, IDataModelGods
{
	[JsonProperty("Cards")]
	public List<DataModelCard> Cards;

	[JsonProperty("Shards")]
	public Dictionary<string, int> Shards;

	[JsonProperty("AltarsMultipliers")]
	public float[] AltarsMultipliers;

	[JsonProperty("NewFoundedCards")]
	public Dictionary<string, bool> NewFoundedCards;

	[ProtoMember(1, Name = "Cards")]
	[JsonIgnore]
	public List<DataModelCard> CardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Shards")]
	[JsonIgnore]
	public Dictionary<string, int> ShardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "AltarsMultipliers")]
	[JsonIgnore]
	public float[] AltarsMultipliersProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "NewFoundedCards")]
	[JsonIgnore]
	public Dictionary<string, bool> NewFoundedCardsProto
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
	IReadOnlyList<IDataModelCard> IDataModelGods.Cards => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, int> IDataModelGods.Shards => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, bool> IDataModelGods.NewFoundedCards => null;

	public DataModelCard GetCard(string cardId)
	{
		return null;
	}

	public bool HasShard(string cardId, int amount)
	{
		return false;
	}

	public float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType)
	{
		return 0f;
	}

	public bool IsNewCard(string cardId)
	{
		return false;
	}

	public bool IsAnyNewCardByType(ConfigEnums.CardTypes cardType)
	{
		return false;
	}

	public int NewCardsCount()
	{
		return 0;
	}

	public bool TrySpendShard(string cardId, ConfigEnums.CardTypes cardType, int amount, List<IDataEventBase> analytics, SourceData source)
	{
		return false;
	}
}
