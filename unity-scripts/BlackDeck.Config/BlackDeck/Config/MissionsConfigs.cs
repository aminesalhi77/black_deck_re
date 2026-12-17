using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MissionsConfigs", menuName = "ScriptableObject/Missions/MissionsConfigs", order = 102)]
internal class MissionsConfigs : BaseConfig, IConfigMissions, IAutoConfigurable
{
	[SerializeField]
	private List<MissionConfig> missions;

	private Dictionary<string, IConfigMission> missionsIdCache;

	private Dictionary<int, IConfigMission> missionsIndexCache;

	IReadOnlyList<IConfigMission> IConfigMissions.Missions => null;

	IConfigMission IConfigMissions.GetMission(string missionId)
	{
		return null;
	}

	IConfigMission IConfigMissions.GetMission(int index)
	{
		return null;
	}

	public IConfigMission GetMissionPrevious(IConfigMission mission)
	{
		return null;
	}

	public IEnumerable<IConfigMission> GetMissions(Func<IConfigMission, bool> predicate)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
