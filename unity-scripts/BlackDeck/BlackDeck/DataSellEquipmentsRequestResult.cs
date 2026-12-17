using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataSellEquipmentsRequestResult : BaseResult
{
	public int AmountCoins;

	public List<IDataModelEquipment> SellsEquipments;
}
