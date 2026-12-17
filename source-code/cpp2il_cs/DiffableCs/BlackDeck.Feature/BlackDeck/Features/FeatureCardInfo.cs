namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardInfo : FeatureBase, IFeatureCardInfo, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IAbilitiesObjects, Int32> <>9__5_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IAbilitiesObjects, Int32> <>9__5_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <GetCardAbilityDescription>b__5_1(IAbilitiesObjects a) { }

		[NullableContext(0)]
		internal int <GetCardAbilityDescription>b__5_2(IAbilitiesObjects a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x10
		public AbilitySlot slot; //Field offset: 0x18
		[Nullable(0)]
		public Func<IAbilitiesObjects, Boolean> <>9__0; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		[NullableContext(0)]
		internal bool <GetCardAbilitySlotCount>b__0(IAbilitiesObjects ability) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public int level; //Field offset: 0x10
		[Nullable(0)]
		public Func<IAbilitiesObjects, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <GetCardAbilityLevelsInfo>b__0(IAbilitiesObjects a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public int level; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		[NullableContext(0)]
		internal bool <GetCardAbilityDescription>b__0(IAbilitiesObjects a) { }

	}

	private DataFeatureCardInfo _dataFeatureCardInfo; //Field offset: 0x10

	public FeatureCardInfo() { }

	private void ApplyModifier(EquipmentAttributeType attributeType, float value, Dictionary<CardPropertyType, Single> stats, IDeckCard card) { }

	private void ApplyModifier(AbilityStatsType attributeType, float value, Dictionary<CardPropertyType, Single> stats) { }

	public override string GetCardAbilityDescription(IDeckCard card, AbilitySlot slot, int level) { }

	public override string GetCardAbilityDescription(IConfigAbilityBase ability, IDeckCard card) { }

	public override List<String> GetCardAbilityLevelsInfo(IDeckCard card, AbilitySlot slot) { }

	private string GetCardAbilityShortDescription(IConfigAbilityBase ability) { }

	public int GetCardAbilitySlotCount(IDeckCard card) { }

	public int GetCardEquipmentSlotCount(IDeckCard card) { }

	public Dictionary<EquipmentAttributeType, Single> GetCardEquipmentStats(IDataModelEquipment equip, IDeckCard card) { }

	public Dictionary<CardPropertyType, Single> GetCardEquipmentStatsRaw(IDataModelEquipment equipment, IDeckCard card) { }

	public Dictionary<CardPropertyType, Single> GetCardEquipmentStatsRaw(IDeckCard card) { }

	public Dictionary<CardPropertyType, Single> GetCardSkillEffects(IDeckCard card) { }

	public override Dictionary<CardPropertyType, Single> GetCardSkillEffectsBySlot(IDeckCard card, AbilitySlot abilitySlot) { }

	public override bool IsSpecialCardInfo(IConfigCard configCard) { }

	public virtual void OnInitialized() { }

}

