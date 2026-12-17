using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelMission
{
	string Id { get; }

	int Tier { get; }

	DataTypes.MissionType Type { get; }

	MissionTrigger Trigger { get; }

	IConfigMission Config { get; }

	bool IsAvailable { get; }

	bool IsCollected { get; }

	bool IsComplete { get; }

	bool IsLocked { get; }

	int ValueCurrent { get; }

	int TargetValue { get; }

	IDataModelMission? PrevMission { get; }

	void CheckIsAvailable(IDataRootModelMissions missions);

	IReadOnlyList<IDataModelItem> GetReward(IGameRandom random = null);

	void ClearRewardCache();
}
