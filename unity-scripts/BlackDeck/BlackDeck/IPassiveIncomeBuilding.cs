namespace BlackDeck;

public interface IPassiveIncomeBuilding
{
	ConfigEnums.BuildingType Type { get; }

	int SlotCount { get; }
}
