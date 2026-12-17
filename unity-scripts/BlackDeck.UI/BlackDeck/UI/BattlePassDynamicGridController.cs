using System.Collections.Generic;

namespace BlackDeck.UI;

public class BattlePassDynamicGridController
{
	public List<IDataModelMission> Rewards { get; }

	public int Level { get; }

	public int NextReward { get; }

	public IFeatureBattlePass FeatureBattlePass { get; }

	public BattlePassDynamicGridController(List<IDataModelMission> rewards, int level, int nextReward, IFeatureBattlePass featureBattlePass)
	{
	}
}
