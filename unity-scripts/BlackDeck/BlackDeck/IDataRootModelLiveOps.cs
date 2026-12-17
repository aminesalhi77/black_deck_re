using System.Collections.Generic;

namespace BlackDeck;

public interface IDataRootModelLiveOps
{
	IReadOnlyDictionary<string, IDataModelLiveOps> LiveOps { get; }

	IDataModelTempleRaiding TempleRaiding { get; }

	IDataModelBattlePass BattlePass { get; }

	IReadOnlyDictionary<string, int> SeasonShownNewWeekPopUps { get; }
}
