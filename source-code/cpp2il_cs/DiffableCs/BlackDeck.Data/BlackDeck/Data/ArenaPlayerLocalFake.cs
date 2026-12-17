namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal class ArenaPlayerLocalFake : ArenaPlayerLocal
{
	private readonly int _fakeTraitLevel; //Field offset: 0x38
	private readonly Dictionary<String, List`1<NetworkPlayerDeckCardSkin>> _cardSkins; //Field offset: 0x40

	public virtual IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> CardSkins
	{
		 get { } //Length: 8
	}

	public ArenaPlayerLocalFake(IDataContext context, int fakeTraitLevel, IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> cardSkins) { }

	public virtual IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> get_CardSkins() { }

	public virtual int GetTraitLevel(IConfigCard card, string cardId) { }

}

