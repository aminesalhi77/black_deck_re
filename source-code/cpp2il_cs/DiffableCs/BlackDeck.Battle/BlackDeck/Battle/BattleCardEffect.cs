namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardEffect : IBattleCardEffect, IBattleDataCardEffect
{
	[CompilerGenerated]
	private readonly AbilityType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private AbilityType <SuppressType>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Guid <Guid>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<String> <Tags>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IBattleCard <Owner>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IBattleCard <Target>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IBattleCard <Source>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IDeckCard <SourceOrigin>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IDeckCard <TargetOrigin>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IBattleCardAbilityBase <Ability>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly AbilityTriggerType <TriggerType>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IReadOnlyList<IBattleCard> <TriggerCards>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private bool <IsPause>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private int <Turn>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private int <Duration>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly bool <RemoveOnDeath>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private int <Parameter>k__BackingField; //Field offset: 0x80
	private BigNumber _value; //Field offset: 0x88
	[CompilerGenerated]
	private readonly bool <StaticValue>k__BackingField; //Field offset: 0x98
	private BigNumber _effectCapValue; //Field offset: 0xA0

	public override IBattleCardAbilityBase Ability
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override int Duration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override AbilityDurationType DurationType
	{
		 get { } //Length: 300
	}

	public override Guid Guid
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public private override bool IsPause
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool IsTargetCardEnemy
	{
		 get { } //Length: 292
	}

	public override IBattleCard Owner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Parameter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override AbilityPhaseOutType PhaseOutType
	{
		 get { } //Length: 304
	}

	public override bool RemoveOnDeath
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IBattleCard Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string SourceCardId
	{
		 get { } //Length: 280
	}

	public override IDeckCard SourceOrigin
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool StaticValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override AbilityType SuppressType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override List<String> Tags
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IBattleCard Target
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string TargetCardId
	{
		 get { } //Length: 280
	}

	public override IDeckCard TargetOrigin
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyList<IBattleCard> TriggerCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override AbilityTriggerType TriggerType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override int Turn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override AbilityType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override BigNumber Value
	{
		 get { } //Length: 12
		private set { } //Length: 276
	}

	public BattleCardEffect(List<String> tags, IBattleCard owner, IBattleCard source, IBattleCard target, IBattleCardAbilityBase ability, BigNumber triggerValue, AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards, int overrideDuration = -1) { }

	public BattleCardEffect(AbilityType type, IBattleCard owner, IBattleCard source, IBattleCard target, BigNumber effectValue, AbilityTriggerType triggerType) { }

	public BattleCardEffect(AbilityType type, IBattleCardEffect effect, AbilityTriggerType triggerType) { }

	private void CalculateValue() { }

	public override bool EffectIsEnded() { }

	public override void ForceUpdateDuration(int duration) { }

	public override void ForceUpdateValue(BigNumber value) { }

	[CompilerGenerated]
	public override IBattleCardAbilityBase get_Ability() { }

	[CompilerGenerated]
	public override int get_Duration() { }

	public override AbilityDurationType get_DurationType() { }

	[CompilerGenerated]
	public override Guid get_Guid() { }

	[CompilerGenerated]
	public override bool get_IsPause() { }

	public override bool get_IsTargetCardEnemy() { }

	[CompilerGenerated]
	public override IBattleCard get_Owner() { }

	[CompilerGenerated]
	public override int get_Parameter() { }

	public override AbilityPhaseOutType get_PhaseOutType() { }

	[CompilerGenerated]
	public override bool get_RemoveOnDeath() { }

	[CompilerGenerated]
	public override IBattleCard get_Source() { }

	public override string get_SourceCardId() { }

	[CompilerGenerated]
	public override IDeckCard get_SourceOrigin() { }

	[CompilerGenerated]
	public override bool get_StaticValue() { }

	[CompilerGenerated]
	public override AbilityType get_SuppressType() { }

	[CompilerGenerated]
	public override List<String> get_Tags() { }

	[CompilerGenerated]
	public override IBattleCard get_Target() { }

	public override string get_TargetCardId() { }

	[CompilerGenerated]
	public override IDeckCard get_TargetOrigin() { }

	[CompilerGenerated]
	public override IReadOnlyList<IBattleCard> get_TriggerCards() { }

	[CompilerGenerated]
	public override AbilityTriggerType get_TriggerType() { }

	[CompilerGenerated]
	public override int get_Turn() { }

	[CompilerGenerated]
	public override AbilityType get_Type() { }

	public override BigNumber get_Value() { }

	private IBattleCardState GetTriggerCardState() { }

	public override bool IsShockableEffect() { }

	private void ModifyDuration() { }

	private void ModifyValue() { }

	public override void PauseEffect(bool isPause) { }

	public override void RemoveValue() { }

	private void RoundValue(BigNumber strength) { }

	[CompilerGenerated]
	private void set_Duration(int value) { }

	[CompilerGenerated]
	private void set_IsPause(bool value) { }

	[CompilerGenerated]
	public override void set_Parameter(int value) { }

	[CompilerGenerated]
	private void set_SuppressType(AbilityType value) { }

	[CompilerGenerated]
	private void set_Turn(int value) { }

	private void set_Value(BigNumber value) { }

	public override void SetSuppressType(AbilityType suppressType) { }

	public override void TurnCompleted() { }

	public override void UpdateEffectCapValue(BigNumber effectCapValue, BigNumber newEffectValue) { }

	public override void UpdateValue() { }

}

