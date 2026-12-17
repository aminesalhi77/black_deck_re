namespace BlackDeck;

[NullableContext(1)]
public interface IDataRootModelMissions
{

	public IReadOnlyList<IDataModelMission> Missions
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<MissionType, Int32> Tiers
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelMission> get_Missions() { }

	public IReadOnlyDictionary<MissionType, Int32> get_Tiers() { }

	public IDataModelMission GetMission(Func<IDataModelMission, Boolean> predicate) { }

	public IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, Boolean> predicate) { }

}

