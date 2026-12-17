using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataRootModelCards
{
	[JsonProperty("Cards")]
	public List<DataModelCard> Cards;

	[JsonProperty("FoundCards")]
	public List<string> FoundCards;

	[JsonProperty("NewFoundCards")]
	public List<string> NewFoundCards;

	[JsonProperty("ClaimRewardCards")]
	public List<string> ClaimRewardCards;

	[JsonProperty("SummonIndices")]
	public List<DataModelIndexSummon> SummonIndices;

	public DataRootModelCards()
	{
	}

	public DataRootModelCards(List<DataModelCard> cards)
	{
	}

	public DataRootModelCards(List<DataModelCard> cards, List<DataModelIndexSummon> indexes)
	{
	}
}
