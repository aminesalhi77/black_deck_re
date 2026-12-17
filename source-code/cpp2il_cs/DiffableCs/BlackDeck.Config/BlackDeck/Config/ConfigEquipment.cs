namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EquipmentConfig", menuName = "ScriptableObject/Equipment/EquipmentConfig", order = 101)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigEquipment : BaseConfig, IConfigEquipment
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public EquipmentRarity rarity; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal bool <GetRarityConfig>b__0(EquipmentRarityConfig x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public EquipmentSlot slot; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal bool <GetLockSlotInfo>b__0(EquipmentLockSlotConfig x) { }

	}

	[SerializeField]
	private SetEquipmentConfigs setEquipmentConfig; //Field offset: 0x18
	[SerializeField]
	private EquipmentPrimaryStatGenerationConfig equipmentPrimaryStatGenerationConfig; //Field offset: 0x20
	[SerializeField]
	private EquipmentSecondaryStatGenerationConfig equipmentSecondaryStatGenerationConfig; //Field offset: 0x28
	[SerializeField]
	private ItemGenerationDefinitionsConfig itemGenerationDefinitionsConfig; //Field offset: 0x30
	[SerializeField]
	private ItemGenerationWeightsConfig itemGenerationWeights; //Field offset: 0x38
	[SerializeField]
	private EquipmentTableConfig equipmentTableConfig; //Field offset: 0x40
	[SerializeField]
	private int maxSlots; //Field offset: 0x48
	[SerializeField]
	private List<String> notStackTags; //Field offset: 0x50
	[SerializeField]
	private List<String> notHeroTags; //Field offset: 0x58
	[SerializeField]
	private List<EquipmentRarityConfig> rarityConfigs; //Field offset: 0x60
	[SerializeField]
	private List<EquipmentLockSlotConfig> lockSlotConfigs; //Field offset: 0x68
	[SerializeField]
	private List<Int32> upgradeOptionsLockByRank; //Field offset: 0x70

	public override IConfigEquipmentPrimaryStatGeneration EquipmentPrimaryStatGenerationConfig
	{
		 get { } //Length: 8
	}

	public override IConfigEquipmentSecondaryStatGeneration EquipmentSecondaryStatGenerationConfigs
	{
		 get { } //Length: 8
	}

	public override IConfigEquipmentTable EquipmentTableConfig
	{
		 get { } //Length: 8
	}

	public override IConfigItemGenerationDefinitions ItemGenerationDefinitionsConfig
	{
		 get { } //Length: 8
	}

	public override IConfigItemGenerationWeights ItemGenerationWeights
	{
		 get { } //Length: 8
	}

	public override int MaxSlots
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> NotHeroTags
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> NotStackTags
	{
		 get { } //Length: 8
	}

	public override IConfigsSetEquipment SetEquipmentConfig
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> UpgradeOptionsLockByRank
	{
		 get { } //Length: 8
	}

	public ConfigEquipment() { }

	public override IConfigEquipmentPrimaryStatGeneration get_EquipmentPrimaryStatGenerationConfig() { }

	public override IConfigEquipmentSecondaryStatGeneration get_EquipmentSecondaryStatGenerationConfigs() { }

	public override IConfigEquipmentTable get_EquipmentTableConfig() { }

	public override IConfigItemGenerationDefinitions get_ItemGenerationDefinitionsConfig() { }

	public override IConfigItemGenerationWeights get_ItemGenerationWeights() { }

	public override int get_MaxSlots() { }

	public override IReadOnlyList<String> get_NotHeroTags() { }

	public override IReadOnlyList<String> get_NotStackTags() { }

	public override IConfigsSetEquipment get_SetEquipmentConfig() { }

	public override IReadOnlyList<Int32> get_UpgradeOptionsLockByRank() { }

	public override IConfigEquipmentLockSlot GetLockSlotInfo(EquipmentSlot slot) { }

	public override IEquipmentRarityConfig GetRarityConfig(EquipmentRarity rarity) { }

}

