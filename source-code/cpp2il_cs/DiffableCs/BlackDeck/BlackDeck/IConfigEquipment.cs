namespace BlackDeck;

[NullableContext(1)]
public interface IConfigEquipment
{

	public IConfigEquipmentPrimaryStatGeneration EquipmentPrimaryStatGenerationConfig
	{
		 get { } //Length: 0
	}

	public IConfigEquipmentSecondaryStatGeneration EquipmentSecondaryStatGenerationConfigs
	{
		 get { } //Length: 0
	}

	public IConfigEquipmentTable EquipmentTableConfig
	{
		 get { } //Length: 0
	}

	public IConfigItemGenerationDefinitions ItemGenerationDefinitionsConfig
	{
		 get { } //Length: 0
	}

	public IConfigItemGenerationWeights ItemGenerationWeights
	{
		 get { } //Length: 0
	}

	public int MaxSlots
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> NotHeroTags
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> NotStackTags
	{
		 get { } //Length: 0
	}

	public IConfigsSetEquipment SetEquipmentConfig
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> UpgradeOptionsLockByRank
	{
		 get { } //Length: 0
	}

	public IConfigEquipmentPrimaryStatGeneration get_EquipmentPrimaryStatGenerationConfig() { }

	public IConfigEquipmentSecondaryStatGeneration get_EquipmentSecondaryStatGenerationConfigs() { }

	public IConfigEquipmentTable get_EquipmentTableConfig() { }

	public IConfigItemGenerationDefinitions get_ItemGenerationDefinitionsConfig() { }

	public IConfigItemGenerationWeights get_ItemGenerationWeights() { }

	public int get_MaxSlots() { }

	public IReadOnlyList<String> get_NotHeroTags() { }

	public IReadOnlyList<String> get_NotStackTags() { }

	public IConfigsSetEquipment get_SetEquipmentConfig() { }

	public IReadOnlyList<Int32> get_UpgradeOptionsLockByRank() { }

	public IConfigEquipmentLockSlot GetLockSlotInfo(EquipmentSlot slot) { }

	public IEquipmentRarityConfig GetRarityConfig(EquipmentRarity rarity) { }

}

