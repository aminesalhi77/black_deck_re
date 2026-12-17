namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelFuse
{

	public IReadOnlyList<String> ActiveFuses
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> IdShowedAlerts
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> get_ActiveFuses() { }

	public IReadOnlyList<String> get_IdShowedAlerts() { }

	public int GetLimit(string fuseId) { }

	public string GetSelectedCardId(string fuseId, int slotIndex) { }

	public bool IsAlertShowed(string id) { }

	public bool IsCardIdSelected(string fuseId, string cardId) { }

	public bool IsCardsInFuse(string cardId) { }

}

