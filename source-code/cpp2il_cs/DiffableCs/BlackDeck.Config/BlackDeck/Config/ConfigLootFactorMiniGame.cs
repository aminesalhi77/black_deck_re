namespace BlackDeck.Config;

internal class ConfigLootFactorMiniGame : IConfigLootFactorMiniGame
{
	[SerializeField]
	private LootFactorType _factorType; //Field offset: 0x10
	[SerializeField]
	private int _factorValue; //Field offset: 0x14

	public override LootFactorType FactorType
	{
		 get { } //Length: 8
	}

	public override int FactorValue
	{
		 get { } //Length: 8
	}

	internal ConfigLootFactorMiniGame(LootFactorType factorType, int factorValue) { }

	public override LootFactorType get_FactorType() { }

	public override int get_FactorValue() { }

}

