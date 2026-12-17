using System.Collections.Generic;

namespace BlackDeck.Features;

public class BattlePuzzlesFakeMission : IDataModelMission
{
	private IReadOnlyList<IDataModelItem> _reward;

	public string Id { get; }

	public int Tier { get; }

	public DataTypes.MissionType Type { get; }

	public MissionTrigger Trigger { get; }

	public IConfigMission Config { get; }

	public bool IsAvailable { get; }

	public bool IsCollected { get; }

	public bool IsComplete { get; }

	public bool IsLocked { get; }

	public int ValueCurrent { get; }

	public int TargetValue { get; }

	public IDataModelMission PrevMission { get; }

	public void CheckIsAvailable(IDataRootModelMissions missions)
	{
	}

	IReadOnlyList<IDataModelItem> IDataModelMission.GetReward(IGameRandom random)
	{
		return null;
	}

	public void ClearRewardCache()
	{
	}

	public BattlePuzzlesFakeMission(bool isComplete, int valueCurrent, int targetValue, IReadOnlyList<IDataModelItem> reward)
	{
	}
}
