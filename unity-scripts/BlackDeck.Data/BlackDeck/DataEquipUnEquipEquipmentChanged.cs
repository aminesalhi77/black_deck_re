using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataEquipUnEquipEquipmentChanged : IDataEquipUnEquipEquipmentChanged, IDataEventBase, IEventBase
{
	public IReadOnlyList<IDataModelEquipment> EquipEquipmentID { get; set; }

	public IReadOnlyList<IDataModelEquipment> UnEquipEquipmentID { get; set; }

	public string CardId { get; set; }

	public bool IsDestroy { get; set; }

	public bool IsAll { get; set; }

	public ConfigEnums.EquipUnEquipEquipmentEventSource Source { get; set; }
}
