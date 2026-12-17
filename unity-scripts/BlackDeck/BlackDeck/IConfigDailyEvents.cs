using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigDailyEvents
{
	int TowerFirstConst { get; }

	int TowerSecondConst { get; }

	IReadOnlyList<IUnitsBucket> TowerBuckets { get; }

	IReadOnlyList<IEventTowerFloor> TowerFloors { get; }

	IReadOnlyList<IEventTowerCheckPoint> TowerCheckPoints { get; }

	IEventTowerFloor TowerLastFloorEndless { get; }
}
