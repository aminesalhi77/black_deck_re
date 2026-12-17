using System.Collections.Generic;

namespace BlackDeck;

public sealed class CheatAddCardsRequest : BaseRequest<CheatAddCardsRequest, CheatAddCardsResult>
{
	public List<string> Ids;

	public int Level;

	public int Stars;

	public int Ascend;

	public int FoilLevel;

	public int TraitLevel;
}
