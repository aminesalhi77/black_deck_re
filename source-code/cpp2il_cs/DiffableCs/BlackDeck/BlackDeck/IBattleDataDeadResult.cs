namespace BlackDeck;

[NullableContext(1)]
public interface IBattleDataDeadResult
{

	public string CardConfigId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> LastAttackingCardTags
	{
		 get { } //Length: 0
	}

	public int TurnWhenDied
	{
		 get { } //Length: 0
	}

	public string get_CardConfigId() { }

	public IReadOnlyList<String> get_LastAttackingCardTags() { }

	public int get_TurnWhenDied() { }

}

