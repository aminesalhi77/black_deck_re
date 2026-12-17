namespace BlackDeck;

[NullableContext(1)]
public interface IPassiveIncomeBuildingsConfig
{

	public IReadOnlyList<IGemMineLevel> GemMineLevels
	{
		 get { } //Length: 0
	}

	public bool IsGemMineDisabled
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IPassiveIncomeBuilding> PassiveIncomeBuildings
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ISparringPitLevel> SparringPitLevels
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IGemMineLevel> get_GemMineLevels() { }

	public bool get_IsGemMineDisabled() { }

	public IReadOnlyList<IPassiveIncomeBuilding> get_PassiveIncomeBuildings() { }

	public IReadOnlyList<ISparringPitLevel> get_SparringPitLevels() { }

}

