namespace BlackDeck;

[NullableContext(1)]
public interface IBattleCardAbilityBase
{

	public AbilityType AbilityType
	{
		 get { } //Length: 0
	}

	public IConfigAbilityBase Config
	{
		 get { } //Length: 0
	}

	public Guid Guid
	{
		 get { } //Length: 0
	}

	public IBattleCard Owner
	{
		 get { } //Length: 0
	}

	public IBattleCard Source
	{
		 get { } //Length: 0
	}

	public List<String> Tags
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<AbilityTriggerType> TriggerType
	{
		 get { } //Length: 0
	}

	public int Turns
	{
		 get { } //Length: 0
	}

	public void ChangeTurns(int amount) { }

	public bool CheckChanceOnTrigger() { }

	public bool CheckLimit() { }

	public IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards) { }

	public AbilityType get_AbilityType() { }

	public IConfigAbilityBase get_Config() { }

	public Guid get_Guid() { }

	public IBattleCard get_Owner() { }

	public IBattleCard get_Source() { }

	public List<String> get_Tags() { }

	public IReadOnlyList<AbilityTriggerType> get_TriggerType() { }

	public int get_Turns() { }

	public int GetCurrentLimit() { }

	public void NextTurn() { }

	public void ResetTurns() { }

	public void TargetUsageError() { }

	public void Usage() { }

	public void ValidateTurns() { }

}

