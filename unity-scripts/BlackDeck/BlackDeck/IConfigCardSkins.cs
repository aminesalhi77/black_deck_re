using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCardSkins
{
	IReadOnlyList<IConfigCardSkin> Skins { get; }

	IReadOnlyList<IConfigCardSkinUpgradeLevel> RareUpgradeLevels { get; }

	IReadOnlyList<IConfigCardSkinUpgradeLevel> EpicUpgradeLevels { get; }

	IReadOnlyList<IConfigCardSkinUpgradeLevel> LegendaryUpgradeLevels { get; }

	string RareSkinColorHex { get; }

	string EpicSkinColorHex { get; }

	string LegendarySkinColorHex { get; }

	ConfigEnums.ResourceType ResetResourceType { get; }

	int ResetResourcePrice { get; }

	int ResourceConversionRate { get; }

	bool IsCardSkinsLocked { get; }

	int AvatarSkinUnlockLevel { get; }
}
