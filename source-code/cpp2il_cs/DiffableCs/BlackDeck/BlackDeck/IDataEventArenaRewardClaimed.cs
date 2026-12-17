namespace BlackDeck;

public interface IDataEventArenaRewardClaimed : IDataEventBase, IEventBase
{

	public int CrystalLeagueRewardPosition
	{
		 get { } //Length: 0
	}

	public bool IsAutoClaim
	{
		 get { } //Length: 0
	}

	public Leagues League
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Loot
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int get_CrystalLeagueRewardPosition() { }

	public bool get_IsAutoClaim() { }

	public Leagues get_League() { }

	[NullableContext(1)]
	public IReadOnlyList<IDataModelItem> get_Loot() { }

}

