using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataEventCardAbilityUpgraded : IDataEventCardAbilityUpgraded, IDataEventBase, IEventBase
{
	public string CardId { get; }

	public IDataModelCard OldCard { get; }

	public HashSet<ConfigEnums.AbilitySlot> Skills { get; }

	public DataEventCardAbilityUpgraded(string cardId, IDataModelCard oldCard, HashSet<ConfigEnums.AbilitySlot> skills)
	{
	}
}
