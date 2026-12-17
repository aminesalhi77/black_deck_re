using Newtonsoft.Json;

namespace BlackDeck;

public sealed class CheatSimulationDungeonBattleRequest : BaseRequest<CheatSimulationDungeonBattleRequest, CheatSimulationDungeonBattleResult>
{
	public string Id;

	public int Level;

	public int BattlesCount;

	[JsonConstructor]
	public CheatSimulationDungeonBattleRequest()
	{
	}

	public CheatSimulationDungeonBattleRequest(string id, int level, int battlesCount)
	{
	}
}
