using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventCardAbilityUpgraded : IDataEventBase, IEventBase
{
	string CardId { get; }

	IDataModelCard OldCard { get; }

	HashSet<ConfigEnums.AbilitySlot> Skills { get; }
}
