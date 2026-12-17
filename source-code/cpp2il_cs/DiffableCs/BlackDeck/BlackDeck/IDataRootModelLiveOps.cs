namespace BlackDeck;

[NullableContext(1)]
public interface IDataRootModelLiveOps
{

	public IDataModelBattlePass BattlePass
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IDataModelLiveOps> LiveOps
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> SeasonShownNewWeekPopUps
	{
		 get { } //Length: 0
	}

	public IDataModelTempleRaiding TempleRaiding
	{
		 get { } //Length: 0
	}

	public IDataModelBattlePass get_BattlePass() { }

	public IReadOnlyDictionary<String, IDataModelLiveOps> get_LiveOps() { }

	public IReadOnlyDictionary<String, Int32> get_SeasonShownNewWeekPopUps() { }

	public IDataModelTempleRaiding get_TempleRaiding() { }

}

