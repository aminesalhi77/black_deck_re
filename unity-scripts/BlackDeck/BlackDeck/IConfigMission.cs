using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigMission
{
	string Id { get; }

	int Index { get; }

	string Title { get; }

	string Icon { get; }

	int Tier { get; }

	int Rank { get; }

	string Go { get; }

	IReadOnlyList<string> EventsId { get; }

	bool Countable { get; }

	DataTypes.MissionType Type { get; }

	MissionTrigger Trigger { get; }

	int TargetValue { get; }

	string Group { get; }

	IReadOnlyList<IDataLootConfig> Loot { get; }

	IReadOnlyList<IConfigMissionCondition> Conditions { get; }

	int BlockerMissionIndex { get; }

	bool IsMatch(MissionTrigger trigger, DataMissionConditions checkConditions);
}
