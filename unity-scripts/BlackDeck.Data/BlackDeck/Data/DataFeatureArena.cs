using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureArena : DataFeatureBase
{
	public IDataModelArenaPlayer Player => null;

	public IDataModelArenaPlayer FakePlayer(int fakeTraitLevel, IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>>? cardSkins = null)
	{
		return null;
	}
}
