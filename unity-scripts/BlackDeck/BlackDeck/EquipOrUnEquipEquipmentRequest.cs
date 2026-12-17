using System.Collections.Generic;

namespace BlackDeck;

public class EquipOrUnEquipEquipmentRequest : BaseRequest<EquipOrUnEquipEquipmentRequest, EquipOrUnEquipEquipmentRequestResult>
{
	public IReadOnlyList<ulong>? EquipEquipmentIds;

	public IReadOnlyList<ulong>? UnEquipEquipmentIds;

	public string CardId;

	public bool IsDestroy;

	public bool IsAll;

	public ConfigEnums.EquipUnEquipEquipmentEventSource Source;
}
