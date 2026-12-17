namespace BlackDeck.Data;

public class DeckChanged : IDeckChanged
{
	public string DeckID { get; set; }

	public bool IsActive { get; set; }

	public DeckCardEquipUnEquip State { get; set; }

	public string CardId { get; set; }

	public string PrevDeckPower { get; set; }
}
