using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureAutoEquipDeck : IFeature
{
	event Action<string> OnAutoEquipDeck;

	ConfigEnums.AutoEquipState GetAutoEquipState(string deckId, IReadOnlyList<string> availableTags);

	UniTask AutoEquipDeck(string deckId, IReadOnlyList<string> availableTags, CancellationToken token);

	UniTask UndoAutoEquipDeck(string deckId, CancellationToken token);

	void ResetDeck(string deckId);

	void ResetAllDecks();
}
