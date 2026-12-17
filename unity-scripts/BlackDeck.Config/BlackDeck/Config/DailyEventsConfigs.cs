using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EventsConfig", menuName = "ScriptableObject/EventsConfig")]
internal class DailyEventsConfigs : BaseConfig, IConfigDailyEvents, IAutoConfigurable
{
	[Header("Tower")]
	[SerializeField]
	private int towerFirstConst;

	[SerializeField]
	private int towerSecondConst;

	[SerializeField]
	[Space]
	private List<UnitsBucket> towerBuckets;

	[SerializeField]
	private List<EventTowerFloor> towerFloors;

	[SerializeField]
	private List<EventTowerCheckPoint> towerCheckPoints;

	private List<EventTowerFloor>? _towerFloors;

	public int TowerFirstConst => 0;

	public int TowerSecondConst => 0;

	public IReadOnlyList<IUnitsBucket> TowerBuckets => null;

	public IReadOnlyList<IEventTowerFloor> TowerFloors => null;

	public IReadOnlyList<IEventTowerCheckPoint> TowerCheckPoints => null;

	public IEventTowerFloor TowerLastFloorEndless => null;

	public void UpdateConfig(bool strict)
	{
	}
}
