using System.Collections.Generic;

namespace BlackDeck;

public class SellEquipmentsRequest : BaseRequest<SellEquipmentsRequest, DataSellEquipmentsRequestResult>
{
	public List<ulong> EquipmentIds;

	public override string OperationId => null;
}
