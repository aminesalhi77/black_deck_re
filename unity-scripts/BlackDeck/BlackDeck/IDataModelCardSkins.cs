using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelCardSkins
{
	IReadOnlyList<IDataModelCardSkin> CardSkins { get; }

	IEnumerable<IDataModelCardSkin> GetAttachedSkins(string cardId);

	IDataModelCardSkin GetAttachedSkin(string cardId, string skinId);

	IDataModelCardSkin GetSelectedSkinOnCard(string cardId);

	IDataModelCardSkin FindSkin(Func<IDataModelCardSkin, bool> predicate);

	int GetAvailableCountBySkinId(string skinId);
}
