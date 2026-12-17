namespace BlackDeck;

public sealed class DataSellEquipmentsRequestResult : BaseResult
{
	public int AmountCoins; //Field offset: 0x18
	[Nullable(1)]
	public List<IDataModelEquipment> SellsEquipments; //Field offset: 0x20

	public DataSellEquipmentsRequestResult() { }

}

