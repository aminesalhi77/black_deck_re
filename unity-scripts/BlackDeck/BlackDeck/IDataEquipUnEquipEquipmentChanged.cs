using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEquipUnEquipEquipmentChanged : IDataEventBase, IEventBase
{
	IReadOnlyList<IDataModelEquipment> EquipEquipmentID { get; }

	IReadOnlyList<IDataModelEquipment> UnEquipEquipmentID { get; }

	string CardId { get; }

	bool IsDestroy { get; }

	bool IsAll { get; }

	ConfigEnums.EquipUnEquipEquipmentEventSource Source { get; }
}
