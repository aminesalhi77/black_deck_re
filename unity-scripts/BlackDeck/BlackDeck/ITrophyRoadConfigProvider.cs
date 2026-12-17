using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface ITrophyRoadConfigProvider
{
	List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs();

	UniTask<IConfigTrophyRoad> GetTrophyRoadConfigAsync(string trophyRoadId);

	IConfigLiveOpsEvent GetEventConfig(string trophyRoadId);

	int GetRank(IDataPlayer playerData);
}
