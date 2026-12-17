namespace BlackDeck;

[NullableContext(1)]
public interface IConfigMissions
{

	public IReadOnlyList<IConfigMission> Missions
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigMission> get_Missions() { }

	public IConfigMission GetMission(string missionId) { }

	[NullableContext(2)]
	public IConfigMission GetMission(int index) { }

	public IConfigMission GetMissionPrevious(IConfigMission mission) { }

	public IEnumerable<IConfigMission> GetMissions(Func<IConfigMission, Boolean> predicate) { }

}

