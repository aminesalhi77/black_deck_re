namespace BlackDeck;

public interface IDataLootStage : IDataLoot
{
	int StaminaCost { get; }

	IDataCardUpgradeAfterBattleConfig CardUpgradeAfterBattle { get; }
}
