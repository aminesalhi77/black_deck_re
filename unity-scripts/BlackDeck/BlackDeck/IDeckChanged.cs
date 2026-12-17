namespace BlackDeck;

public interface IDeckChanged
{
	string DeckID { get; set; }

	bool IsActive { get; }

	DeckCardEquipUnEquip State { get; set; }

	string CardId { get; set; }

	string PrevDeckPower { get; set; }
}
