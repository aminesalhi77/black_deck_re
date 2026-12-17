using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigEquipment
{
	IConfigsSetEquipment SetEquipmentConfig { get; }

	IConfigEquipmentPrimaryStatGeneration EquipmentPrimaryStatGenerationConfig { get; }

	IConfigEquipmentSecondaryStatGeneration EquipmentSecondaryStatGenerationConfigs { get; }

	IConfigItemGenerationDefinitions ItemGenerationDefinitionsConfig { get; }

	IConfigItemGenerationWeights ItemGenerationWeights { get; }

	IConfigEquipmentTable EquipmentTableConfig { get; }

	int MaxSlots { get; }

	IReadOnlyList<string> NotStackTags { get; }

	IReadOnlyList<string> NotHeroTags { get; }

	IReadOnlyList<int> UpgradeOptionsLockByRank { get; }

	IEquipmentRarityConfig GetRarityConfig(EquipmentRarity rarity);

	IConfigEquipmentLockSlot GetLockSlotInfo(EquipmentSlot slot);
}
