namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EquipmentPrimaryStatGenerationConfig", menuName = "ScriptableObject/Equipment/EquipmentPrimaryStatGenerationConfig", order = 101)]
public class EquipmentPrimaryStatGenerationConfig : BaseConfig, IConfigEquipmentPrimaryStatGeneration, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EquipmentPrimaryStatConfig, Int32> <>9__3_0; //Field offset: 0x8
		public static Func<EquipmentPrimaryStatConfig, Int32> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <get_StatsMap>b__3_0(EquipmentPrimaryStatConfig x) { }

		internal int <get_StatsMap>b__3_1(EquipmentPrimaryStatConfig x) { }

	}

	[Nullable(1)]
	[SerializeField]
	private List<EquipmentPrimaryStatConfig> equipmentPrimaryStatConfigs; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 2, 1})]
	private List<EquipmentPrimaryStatConfig>[3] _statsMap; //Field offset: 0x20

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	private List<EquipmentPrimaryStatConfig>[3] StatsMap
	{
		private get { } //Length: 1380
	}

	public EquipmentPrimaryStatGenerationConfig() { }

	private List<EquipmentPrimaryStatConfig>[3] get_StatsMap() { }

	[NullableContext(1)]
	private EquipmentPrimaryStatConfig GetEquipmentPrimaryStatConfig(int rank, int level, EquipmentSlot slot, EquipmentAttributeType attributeType) { }

	public override float GetValue(int rank, int level, EquipmentSlot slot, EquipmentAttributeType attributeType) { }

	public override void UpdateConfig(bool strict) { }

}

