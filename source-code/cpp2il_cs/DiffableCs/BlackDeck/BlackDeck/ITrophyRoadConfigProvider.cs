namespace BlackDeck;

[NullableContext(1)]
public interface ITrophyRoadConfigProvider
{

	public List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs() { }

	public IConfigLiveOpsEvent GetEventConfig(string trophyRoadId) { }

	public int GetRank(IDataPlayer playerData) { }

	public UniTask<IConfigTrophyRoad> GetTrophyRoadConfigAsync(string trophyRoadId) { }

}

