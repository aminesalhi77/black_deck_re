namespace BlackDeck;

[NullableContext(1)]
public interface IDeckChanged
{

	public string CardId
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string DeckID
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public string PrevDeckPower
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public DeckCardEquipUnEquip State
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_CardId() { }

	public string get_DeckID() { }

	public bool get_IsActive() { }

	public string get_PrevDeckPower() { }

	public DeckCardEquipUnEquip get_State() { }

	public void set_CardId(string value) { }

	public void set_DeckID(string value) { }

	public void set_PrevDeckPower(string value) { }

	public void set_State(DeckCardEquipUnEquip value) { }

}

