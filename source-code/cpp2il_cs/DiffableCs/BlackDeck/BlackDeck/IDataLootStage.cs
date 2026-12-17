namespace BlackDeck;

[NullableContext(1)]
public interface IDataLootStage : IDataLoot
{

	public IDataCardUpgradeAfterBattleConfig CardUpgradeAfterBattle
	{
		 get { } //Length: 0
	}

	public int StaminaCost
	{
		 get { } //Length: 0
	}

	public IDataCardUpgradeAfterBattleConfig get_CardUpgradeAfterBattle() { }

	public int get_StaminaCost() { }

}

