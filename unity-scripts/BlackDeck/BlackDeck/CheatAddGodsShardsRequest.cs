using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public class CheatAddGodsShardsRequest : BaseRequest<CheatAddGodsShardsRequest, CheatAddGodsShardsResult>
{
	public List<string> CardsIds;

	public int Level;

	public int Rank;

	public int Count;

	[JsonConstructor]
	public CheatAddGodsShardsRequest()
	{
	}

	public CheatAddGodsShardsRequest(List<string> cardsIds, int count, int level, int rank)
	{
	}
}
