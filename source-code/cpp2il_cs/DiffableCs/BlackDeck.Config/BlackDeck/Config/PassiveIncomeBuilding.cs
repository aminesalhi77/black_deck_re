namespace BlackDeck.Config;

public class PassiveIncomeBuilding : IPassiveIncomeBuilding
{
	[FromCsv("%Buildings")]
	[SerializeField]
	private BuildingType type; //Field offset: 0x10
	[FromCsv("SlotCount")]
	[SerializeField]
	private int slotCount; //Field offset: 0x14

	private override int BlackDeck.IPassiveIncomeBuilding.SlotCount
	{
		private get { } //Length: 8
	}

	private override BuildingType BlackDeck.IPassiveIncomeBuilding.Type
	{
		private get { } //Length: 8
	}

	public PassiveIncomeBuilding() { }

	private override int BlackDeck.IPassiveIncomeBuilding.get_SlotCount() { }

	private override BuildingType BlackDeck.IPassiveIncomeBuilding.get_Type() { }

}

