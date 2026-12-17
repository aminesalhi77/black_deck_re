namespace BlackDeck;

[NullableContext(1)]
public interface IGuildWarBastionInfo
{

	public NetworkGuildWarAction Action
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public NetworkGuildWarChampion Champion
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public string DeckId
	{
		 get { } //Length: 0
	}

	public int DeckIndex
	{
		 get { } //Length: 0
	}

	public int SumAttackPoints
	{
		 get { } //Length: 0
	}

	public NetworkGuildWarAction get_Action() { }

	[NullableContext(2)]
	public NetworkGuildWarChampion get_Champion() { }

	public string get_DeckId() { }

	public int get_DeckIndex() { }

	public int get_SumAttackPoints() { }

}

