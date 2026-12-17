namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EquipmentSecondaryStatGenerationConfigs", menuName = "ScriptableObject/Equipment/EquipmentSecondaryStatGenerationConfigs", order = 101)]
[Nullable(0)]
[NullableContext(1)]
public class EquipmentSecondaryStatGenerationConfig : BaseConfig, IConfigEquipmentSecondaryStatGeneration, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<EquipmentSecondaryStatConfig, Int32> <>9__6_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<EquipmentSecondaryStatLevelConfig, Int32> <>9__8_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<EquipmentSecondaryStatLevelConfig, Int32> <>9__8_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_LevelMap>b__8_0(EquipmentSecondaryStatLevelConfig x) { }

		[NullableContext(0)]
		internal int <get_LevelMap>b__8_1(EquipmentSecondaryStatLevelConfig x) { }

		[NullableContext(0)]
		internal int <get_StatsMap>b__6_0(EquipmentSecondaryStatConfig x) { }

	}

	[SerializeField]
	private List<RandomMultiplier> randomMultipliers; //Field offset: 0x18
	[SerializeField]
	private List<EquipmentSecondaryStatConfig> equipmentSecondaryStatConfigs; //Field offset: 0x20
	[SerializeField]
	private List<EquipmentSecondaryStatLevelConfig> equipmentSecondaryStatLevelConfigs; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 2, 1})]
	private List<EquipmentSecondaryStatLevelConfig>[3] _levelMap; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 2, 1})]
	private List<EquipmentSecondaryStatConfig>[2] _statsMap; //Field offset: 0x38

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	private List<EquipmentSecondaryStatLevelConfig>[3] LevelMap
	{
		private get { } //Length: 1380
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	private List<EquipmentSecondaryStatConfig>[2] StatsMap
	{
		private get { } //Length: 1148
	}

	public EquipmentSecondaryStatGenerationConfig() { }

	private List<EquipmentSecondaryStatLevelConfig>[3] get_LevelMap() { }

	private List<EquipmentSecondaryStatConfig>[2] get_StatsMap() { }

	private EquipmentSecondaryStatConfig GetEquipmentSecondaryStatConfigs(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType) { }

	private EquipmentSecondaryStatLevelConfig GetEquipmentSecondaryStatLevelConfig(EquipmentRarity rarity, int level, int index, EquipmentSlot slot) { }

	public override int GetLevel(EquipmentRarity rarity, int level, int index, EquipmentSlot slot) { }

	public override float GetValue(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, int attributeLevel, IGameRandom random) { }

	private float GetValue(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, IGameRandom random) { }

	public override void UpdateConfig(bool strict) { }

}

