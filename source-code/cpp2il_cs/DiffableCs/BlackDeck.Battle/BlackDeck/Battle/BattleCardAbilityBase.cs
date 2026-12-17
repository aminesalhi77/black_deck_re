namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardAbilityBase : IBattleCardAbilityBase
{
	[CompilerGenerated]
	private readonly IBattleCard <Owner>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IBattleCard <Source>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IConfigAbilityBase <Config>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Turns>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Limit>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <TargetLimit>k__BackingField; //Field offset: 0x30
	private int _allyLimitPerTurn; //Field offset: 0x34
	private int _enemyLimitPerTurn; //Field offset: 0x38
	private int _allyLimitTriggersPerTurn; //Field offset: 0x3C
	private int _enemyLimitTriggersPerTurn; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Guid <Guid>k__BackingField; //Field offset: 0x44

	public override AbilityType AbilityType
	{
		 get { } //Length: 164
	}

	public override IConfigAbilityBase Config
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override Guid Guid
	{
		[CompilerGenerated]
		 get { } //Length: 16
	}

	private int Limit
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IBattleCard Owner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IBattleCard Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override List<String> Tags
	{
		 get { } //Length: 172
	}

	private int TargetLimit
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IReadOnlyList<AbilityTriggerType> TriggerType
	{
		 get { } //Length: 176
	}

	public private override int Turns
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BattleCardAbilityBase(IBattleCard owner, IBattleCard source, IConfigAbilityBase config) { }

	public override void ChangeTurns(int amount) { }

	public override bool CheckChanceOnTrigger() { }

	public override bool CheckLimit() { }

	protected bool CheckTriggerChance() { }

	protected bool CheckUse(AbilityTriggerType triggerType) { }

	public override IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards) { }

	public override AbilityType get_AbilityType() { }

	[CompilerGenerated]
	public override IConfigAbilityBase get_Config() { }

	[CompilerGenerated]
	public override Guid get_Guid() { }

	[CompilerGenerated]
	private int get_Limit() { }

	[CompilerGenerated]
	public override IBattleCard get_Owner() { }

	[CompilerGenerated]
	public override IBattleCard get_Source() { }

	public override List<String> get_Tags() { }

	[CompilerGenerated]
	private int get_TargetLimit() { }

	public override IReadOnlyList<AbilityTriggerType> get_TriggerType() { }

	[CompilerGenerated]
	public override int get_Turns() { }

	public override int GetCurrentLimit() { }

	private int GetLimitPerTurn() { }

	private int GetLimitTriggersPerTurn() { }

	protected void IncreaseLimits() { }

	private bool IsPhaseOut() { }

	public override void NextTurn() { }

	public void Reset() { }

	public override void ResetTurns() { }

	[CompilerGenerated]
	private void set_Limit(int value) { }

	[CompilerGenerated]
	private void set_TargetLimit(int value) { }

	[CompilerGenerated]
	private void set_Turns(int value) { }

	public override void TargetUsageError() { }

	public override void Usage() { }

	public override void ValidateTurns() { }

}

