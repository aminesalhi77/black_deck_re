using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IDataRootModelMissions
{
	IReadOnlyList<IDataModelMission> Missions { get; }

	IReadOnlyDictionary<DataTypes.MissionType, int> Tiers { get; }

	IDataModelMission GetMission(Func<IDataModelMission, bool> predicate);

	IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, bool> predicate);
}
