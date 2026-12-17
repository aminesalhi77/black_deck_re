using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelCards : DataRootModelBase
{
	[JsonProperty("Cards")]
	public List<DataModelCard> Cards;

	[JsonProperty("FoundCards")]
	public List<ObscuredString> FoundCards;

	[JsonProperty("NewFoundCards")]
	public List<ObscuredString> NewFoundCards;

	[JsonProperty("ClaimRewardCards")]
	public List<ObscuredString> ClaimRewardCards;

	[JsonProperty("SummonIndices")]
	public List<DataModelIndexSummon> SummonIndices;

	[JsonIgnore]
	[ProtoMember(1, Name = "Cards")]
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

	[ProtoMember(2, Name = "FoundCards")]
	[JsonIgnore]
	public IList<string> FoundCardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "NewFoundCards")]
	[JsonIgnore]
	public IList<string> NewFoundCardsProto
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
	[ProtoMember(4, Name = "ClaimRewardCards")]
	public IList<string> ClaimRewardCardsProto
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
	[ProtoMember(5, Name = "SummonIndices")]
	public List<DataModelIndexSummon> SummonIndicesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataRootModelCards()
	{
	}

	internal DataRootModelCards(List<DataModelCard> cards)
	{
	}

	internal DataRootModelCards(List<DataModelCard> cards, List<DataModelIndexSummon> indexes)
	{
	}
}
