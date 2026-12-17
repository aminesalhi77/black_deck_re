using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigsSetEquipment
{
	IReadOnlyList<IConfigSetEquipment> SetEquipmentConfigs { get; }

	IConfigSetEquipment Get(string setId);
}
