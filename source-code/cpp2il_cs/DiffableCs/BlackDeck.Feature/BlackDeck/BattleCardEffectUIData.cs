namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
internal class BattleCardEffectUIData : IBattleCardEffectUIData
{
	[CompilerGenerated]
	private readonly IBattleCard <BattleCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IBattleCardEffect <BattleCardEffect>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IConfigEquipmentEffect <EquipmentEffect>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BattleCardEffectStatus <BattleCardEffectStatus>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly AbilityType <SuppressedType>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly IConfigSetEquipment <ConfigSetEquipment>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <CurrentDuration>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <Duration>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Color <Color>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <IsDebug>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly float <DistributedAbilityValue>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly int <DistributedAbilityCurrentValue>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private float <Value>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private float <CustomValue>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private float <CurrentValue>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly int <CurrentLimit>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly int <Limit>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private readonly AbilityEffectQualityType <EffectQuality>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly bool <IsFoilEffect>k__BackingField; //Field offset: 0x74
	private readonly CardPropertyType _statEffectType; //Field offset: 0x78

	public IBattleCard BattleCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IBattleCardEffect BattleCardEffect
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCardEffectStatus BattleCardEffectStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override Color Color
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public override IConfigSetEquipment ConfigSetEquipment
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int CurrentDuration
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int CurrentLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private float CurrentValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private float CustomValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int DistributedAbilityCurrentValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float DistributedAbilityValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Duration
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override AbilityEffectQualityType EffectQuality
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IConfigEquipmentEffect EquipmentEffect
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsDebug
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsFoilEffect
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Limit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override AbilityType SuppressedType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private float Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BattleCardEffectUIData(float statValue, CardPropertyType statEffectType, Color color, BattleCardEffectStatus status, bool isDebug) { }

	public BattleCardEffectUIData(IConfigEquipmentEffect effect, IConfigSetEquipment configSetEquipment, Color color, BattleCardEffectStatus status, bool isDebug) { }

	public BattleCardEffectUIData(IBattleCard battleCard, IBattleCardEffect cardEffect, IConfigSetEquipment configSetEquipment, Color color, BattleCardEffectStatus status, bool isDebug) { }

	private bool CheckResurrectDuration(out int stateResurrectTurnUi) { }

	[CompilerGenerated]
	public IBattleCard get_BattleCard() { }

	[CompilerGenerated]
	public override IBattleCardEffect get_BattleCardEffect() { }

	[CompilerGenerated]
	public BattleCardEffectStatus get_BattleCardEffectStatus() { }

	[CompilerGenerated]
	public override Color get_Color() { }

	[CompilerGenerated]
	public override IConfigSetEquipment get_ConfigSetEquipment() { }

	[CompilerGenerated]
	public override int get_CurrentDuration() { }

	[CompilerGenerated]
	public int get_CurrentLimit() { }

	[CompilerGenerated]
	public float get_CurrentValue() { }

	[CompilerGenerated]
	public float get_CustomValue() { }

	[CompilerGenerated]
	public int get_DistributedAbilityCurrentValue() { }

	[CompilerGenerated]
	public float get_DistributedAbilityValue() { }

	[CompilerGenerated]
	public override int get_Duration() { }

	[CompilerGenerated]
	public override AbilityEffectQualityType get_EffectQuality() { }

	[CompilerGenerated]
	public IConfigEquipmentEffect get_EquipmentEffect() { }

	[CompilerGenerated]
	public bool get_IsDebug() { }

	[CompilerGenerated]
	public override bool get_IsFoilEffect() { }

	[CompilerGenerated]
	public int get_Limit() { }

	[CompilerGenerated]
	public override AbilityType get_SuppressedType() { }

	[CompilerGenerated]
	public float get_Value() { }

	public override string GetCardIconName() { }

	private int GetCurrentDuration() { }

	private int GetDuration() { }

	public override string GetEffectIcon() { }

	public string GetEffectLocalizationKey() { }

	public override string GetLabel() { }

	public override bool IsShowCard() { }

	public override bool IsSquare() { }

	[CompilerGenerated]
	private void set_CurrentValue(float value) { }

	[CompilerGenerated]
	private void set_CustomValue(float value) { }

	[CompilerGenerated]
	private void set_Value(float value) { }

	public bool TryMerge(BattleCardEffectUIData other) { }

}

