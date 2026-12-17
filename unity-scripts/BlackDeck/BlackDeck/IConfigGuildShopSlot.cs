using UnityEngine;

namespace BlackDeck;

public interface IConfigGuildShopSlot
{
	string SlotId { get; }

	int GuildLevel { get; }

	int Limit { get; }

	int Price { get; }

	ConfigEnums.ResourceType PayResourceType { get; }

	bool IsFree { get; }

	int FreeSlotCooldown { get; }

	IDataLootConfig LootConfig { get; }

	Color GlowColor { get; }

	bool IsHighlight { get; }

	int PositionOrder { get; }
}
