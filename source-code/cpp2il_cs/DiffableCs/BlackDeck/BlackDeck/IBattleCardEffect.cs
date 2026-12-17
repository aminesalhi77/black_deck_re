namespace BlackDeck;

[NullableContext(1)]
public interface IBattleCardEffect : IBattleDataCardEffect
{

	public IBattleCardAbilityBase Ability
	{
		 get { } //Length: 0
	}

	public int Duration
	{
		 get { } //Length: 0
	}

	public AbilityDurationType DurationType
	{
		 get { } //Length: 0
	}

	public Guid Guid
	{
		 get { } //Length: 0
	}

	public bool IsPause
	{
		 get { } //Length: 0
	}

	public IBattleCard Owner
	{
		 get { } //Length: 0
	}

	public int Parameter
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public AbilityPhaseOutType PhaseOutType
	{
		 get { } //Length: 0
	}

	public bool RemoveOnDeath
	{
		 get { } //Length: 0
	}

	public IBattleCard Source
	{
		 get { } //Length: 0
	}

	public IDeckCard SourceOrigin
	{
		 get { } //Length: 0
	}

	public bool StaticValue
	{
		 get { } //Length: 0
	}

	public AbilityType SuppressType
	{
		 get { } //Length: 0
	}

	public List<String> Tags
	{
		 get { } //Length: 0
	}

	public IBattleCard Target
	{
		 get { } //Length: 0
	}

	public IDeckCard TargetOrigin
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBattleCard> TriggerCards
	{
		 get { } //Length: 0
	}

	public AbilityTriggerType TriggerType
	{
		 get { } //Length: 0
	}

	public int Turn
	{
		 get { } //Length: 0
	}

	public AbilityType Type
	{
		 get { } //Length: 0
	}

	public BigNumber Value
	{
		 get { } //Length: 0
	}

	public bool EffectIsEnded() { }

	public void ForceUpdateDuration(int duration) { }

	public void ForceUpdateValue(BigNumber value) { }

	public IBattleCardAbilityBase get_Ability() { }

	public int get_Duration() { }

	public AbilityDurationType get_DurationType() { }

	public Guid get_Guid() { }

	public bool get_IsPause() { }

	public IBattleCard get_Owner() { }

	public int get_Parameter() { }

	public AbilityPhaseOutType get_PhaseOutType() { }

	public bool get_RemoveOnDeath() { }

	public IBattleCard get_Source() { }

	public IDeckCard get_SourceOrigin() { }

	public bool get_StaticValue() { }

	public AbilityType get_SuppressType() { }

	public List<String> get_Tags() { }

	public IBattleCard get_Target() { }

	public IDeckCard get_TargetOrigin() { }

	public IReadOnlyList<IBattleCard> get_TriggerCards() { }

	public AbilityTriggerType get_TriggerType() { }

	public int get_Turn() { }

	public AbilityType get_Type() { }

	public BigNumber get_Value() { }

	public bool IsShockableEffect() { }

	public void PauseEffect(bool isPause) { }

	public void RemoveValue() { }

	public void set_Parameter(int value) { }

	public void SetSuppressType(AbilityType suppressType) { }

	public void TurnCompleted() { }

	public void UpdateEffectCapValue(BigNumber effectCap, BigNumber newEffectValue) { }

	public void UpdateValue() { }

}

