namespace BlackDeck;

[NullableContext(1)]
public interface IConfigEquipmentTable
{

	public int GetAttributeLevelByRarity(EquipmentRarity rarity, int number) { }

	public int GetBuyPrice(IDataModelEquipment equipment) { }

	public int GetPriceLevelUp(IDataModelEquipment equipment) { }

	public int GetRandomWeightsValue(int level, IGameRandom random) { }

	public int GetSellPrice(IDataModelEquipment equipment) { }

}

