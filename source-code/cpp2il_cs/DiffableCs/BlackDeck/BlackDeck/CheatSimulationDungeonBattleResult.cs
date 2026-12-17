namespace BlackDeck;

public sealed class CheatSimulationDungeonBattleResult : BaseResult
{
	[Nullable(1)]
	public IReadOnlyDictionary<String, Int32> SimulationResultDict; //Field offset: 0x18

	public CheatSimulationDungeonBattleResult() { }

}

