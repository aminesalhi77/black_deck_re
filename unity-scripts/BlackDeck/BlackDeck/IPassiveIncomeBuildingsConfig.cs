using System.Collections.Generic;

namespace BlackDeck;

public interface IPassiveIncomeBuildingsConfig
{
	IReadOnlyList<IPassiveIncomeBuilding> PassiveIncomeBuildings { get; }

	IReadOnlyList<IGemMineLevel> GemMineLevels { get; }

	IReadOnlyList<ISparringPitLevel> SparringPitLevels { get; }

	bool IsGemMineDisabled { get; }
}
