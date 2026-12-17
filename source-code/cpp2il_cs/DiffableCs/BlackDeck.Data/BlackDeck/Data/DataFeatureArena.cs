namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureArena : DataFeatureBase
{

	public IDataModelArenaPlayer Player
	{
		 get { } //Length: 92
	}

	public DataFeatureArena() { }

	public IDataModelArenaPlayer FakePlayer(int fakeTraitLevel, IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> cardSkins = null) { }

	public IDataModelArenaPlayer get_Player() { }

}

