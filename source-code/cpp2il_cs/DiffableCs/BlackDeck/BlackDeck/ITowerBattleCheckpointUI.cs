namespace BlackDeck;

[NullableContext(1)]
public interface ITowerBattleCheckpointUI
{

	public bool IsOpen
	{
		 get { } //Length: 0
	}

	public bool get_IsOpen() { }

	public void Show(IReadOnlyList<IDeckCard> lootCards) { }

}

