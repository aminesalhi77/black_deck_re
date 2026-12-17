using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelFuse
{
	IReadOnlyList<string> IdShowedAlerts { get; }

	IReadOnlyList<string> ActiveFuses { get; }

	int GetLimit(string fuseId);

	string GetSelectedCardId(string fuseId, int slotIndex);

	bool IsCardIdSelected(string fuseId, string cardId);

	bool IsCardsInFuse(string cardId);

	bool IsAlertShowed(string id);
}
