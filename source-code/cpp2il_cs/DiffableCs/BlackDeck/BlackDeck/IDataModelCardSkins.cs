namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelCardSkins
{

	public IReadOnlyList<IDataModelCardSkin> CardSkins
	{
		 get { } //Length: 0
	}

	public IDataModelCardSkin FindSkin(Func<IDataModelCardSkin, Boolean> predicate) { }

	public IReadOnlyList<IDataModelCardSkin> get_CardSkins() { }

	public IDataModelCardSkin GetAttachedSkin(string cardId, string skinId) { }

	public IEnumerable<IDataModelCardSkin> GetAttachedSkins(string cardId) { }

	public int GetAvailableCountBySkinId(string skinId) { }

	public IDataModelCardSkin GetSelectedSkinOnCard(string cardId) { }

}

