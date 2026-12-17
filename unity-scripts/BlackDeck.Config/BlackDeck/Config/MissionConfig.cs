using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MissionConfig", menuName = "ScriptableObject/Missions/MissionConfig", order = 101)]
internal class MissionConfig : BaseConfig, IConfigMission
{
	[SerializeField]
	[Header("Mission ID")]
	internal string id;

	[SerializeField]
	internal int index;

	[SerializeField]
	[Space]
	internal string title;

	[SerializeField]
	internal string icon;

	[SerializeField]
	internal int tier;

	[SerializeField]
	internal string go;

	[SerializeField]
	internal List<string>? eventsId;

	[Header("Mission Data")]
	[SerializeField]
	internal DataTypes.MissionType missionType;

	[SerializeField]
	internal MissionTrigger trigger;

	[SerializeField]
	internal List<MissionConditionConfig> conditions;

	[SerializeField]
	public int rank;

	[SerializeField]
	internal string group;

	[SerializeField]
	internal bool countable;

	[SerializeField]
	internal int blockerMissionIndex;

	[Space]
	[SerializeField]
	internal int targetValue;

	[SerializeField]
	internal List<DataLootConfig> loot;

	string IConfigMission.Id => null;

	int IConfigMission.Index => 0;

	string IConfigMission.Title => null;

	string IConfigMission.Icon => null;

	int IConfigMission.Tier => 0;

	int IConfigMission.Rank => 0;

	string IConfigMission.Go => null;

	IReadOnlyList<string> IConfigMission.EventsId => null;

	bool IConfigMission.Countable => false;

	DataTypes.MissionType IConfigMission.Type => DataTypes.MissionType.Unknown;

	string IConfigMission.Group => null;

	MissionTrigger IConfigMission.Trigger => MissionTrigger.Unknown;

	int IConfigMission.TargetValue => 0;

	IReadOnlyList<IDataLootConfig> IConfigMission.Loot => null;

	IReadOnlyList<IConfigMissionCondition> IConfigMission.Conditions => null;

	int IConfigMission.BlockerMissionIndex => 0;

	public bool IsMatch(MissionTrigger checkTrigger, DataMissionConditions checkConditions)
	{
		return false;
	}

	private bool CheckCondition(MissionConditionConfig conditionConfig, DataMissionConditions checkConditions)
	{
		return false;
	}
}
