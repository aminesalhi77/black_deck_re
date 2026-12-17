namespace BlackDeck;

public interface IConfigEquipmentTable
{
	int GetSellPrice(IDataModelEquipment equipment);

	int GetBuyPrice(IDataModelEquipment equipment);

	int GetPriceLevelUp(IDataModelEquipment equipment);

	int GetRandomWeightsValue(int level, IGameRandom random);

	int GetAttributeLevelByRarity(EquipmentRarity rarity, int number);
}
