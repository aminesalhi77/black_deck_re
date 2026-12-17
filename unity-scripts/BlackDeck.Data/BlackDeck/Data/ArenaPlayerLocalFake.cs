using System.Collections.Generic;

namespace BlackDeck.Data;

internal class ArenaPlayerLocalFake : ArenaPlayerLocal
{
	private readonly int _fakeTraitLevel;

	private readonly Dictionary<string, List<NetworkPlayerDeckCardSkin>> _cardSkins;

	public override IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins => null;

	public ArenaPlayerLocalFake(IDataContext context, int fakeTraitLevel, IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>>? cardSkins)
		: base(null)
	{
	}

	public override int GetTraitLevel(IConfigCard card, string cardId)
	{
		return 0;
	}
}
