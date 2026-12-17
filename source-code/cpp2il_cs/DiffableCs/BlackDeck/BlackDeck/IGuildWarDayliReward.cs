namespace BlackDeck;

[NullableContext(1)]
public interface IGuildWarDayliReward
{

	public IReadOnlyList<IDataModelItem> Loot
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> MvpAttackLoot
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> MvpDefenseLoot
	{
		 get { } //Length: 0
	}

	public string WarId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> get_Loot() { }

	public IReadOnlyList<IDataModelItem> get_MvpAttackLoot() { }

	public IReadOnlyList<IDataModelItem> get_MvpDefenseLoot() { }

	public string get_WarId() { }

}

