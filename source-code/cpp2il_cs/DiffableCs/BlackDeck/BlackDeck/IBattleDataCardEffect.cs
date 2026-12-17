namespace BlackDeck;

[NullableContext(1)]
public interface IBattleDataCardEffect
{

	public bool IsTargetCardEnemy
	{
		 get { } //Length: 0
	}

	public string SourceCardId
	{
		 get { } //Length: 0
	}

	public List<String> Tags
	{
		 get { } //Length: 0
	}

	public string TargetCardId
	{
		 get { } //Length: 0
	}

	public bool get_IsTargetCardEnemy() { }

	public string get_SourceCardId() { }

	public List<String> get_Tags() { }

	public string get_TargetCardId() { }

}

