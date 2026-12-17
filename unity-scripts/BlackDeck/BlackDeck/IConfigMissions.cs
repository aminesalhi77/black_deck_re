using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigMissions
{
	IReadOnlyList<IConfigMission> Missions { get; }

	IConfigMission GetMission(string missionId);

	IConfigMission? GetMission(int index);

	IConfigMission GetMissionPrevious(IConfigMission mission);

	IEnumerable<IConfigMission> GetMissions(Func<IConfigMission, bool> predicate);
}
