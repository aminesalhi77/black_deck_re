using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureAutoBattle : IFeature
{
	UniTask<ILogAutoBattle> StartBattle(bool isUi, IEnumerable<IDataModelCard> playerCards, IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty);

	UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IEnumerable<IDataModelCard> enemyCards);

	UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IReadOnlyList<IDeckCard> enemyCards);

	UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IReadOnlyList<IDeckCard> playerCards, IReadOnlyList<IDeckCard> enemyCards);
}
