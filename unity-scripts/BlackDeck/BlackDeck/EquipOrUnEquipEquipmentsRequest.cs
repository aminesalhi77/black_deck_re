using System.Collections.Generic;

namespace BlackDeck;

public class EquipOrUnEquipEquipmentsRequest : BaseRequest<EquipOrUnEquipEquipmentsRequest, EquipOrUnEquipEquipmentsRequestResult>
{
	public IReadOnlyDictionary<string, IReadOnlyList<ulong>> EquipEquipments;

	public IReadOnlyDictionary<string, IReadOnlyList<ulong>> UnEquipEquipments;

	public ConfigEnums.EquipUnEquipEquipmentEventSource Source;
}
