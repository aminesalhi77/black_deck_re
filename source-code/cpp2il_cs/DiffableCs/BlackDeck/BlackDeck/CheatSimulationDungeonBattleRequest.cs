namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class CheatSimulationDungeonBattleRequest : BaseRequest<CheatSimulationDungeonBattleRequest, CheatSimulationDungeonBattleResult>
{
	public string Id; //Field offset: 0x48
	public int Level; //Field offset: 0x50
	public int BattlesCount; //Field offset: 0x54

	[JsonConstructor]
	public CheatSimulationDungeonBattleRequest() { }

	public CheatSimulationDungeonBattleRequest(string id, int level, int battlesCount) { }

}

