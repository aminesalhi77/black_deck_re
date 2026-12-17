namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTutorialStep : IConfigTutorialBase
{

	public bool BattlePause
	{
		 get { } //Length: 0
	}

	public float BattlePauseDelay
	{
		 get { } //Length: 0
	}

	public RenderMode CanvasMode
	{
		 get { } //Length: 0
	}

	public bool CompleteAllIfNotError
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> ConditionAutoEquipDecks
	{
		 get { } //Length: 0
	}

	public int ConditionBattleTurn
	{
		 get { } //Length: 0
	}

	public IConditionTutorialCards ConditionCards
	{
		 get { } //Length: 0
	}

	public bool ConditionCheckIsBanned
	{
		 get { } //Length: 0
	}

	public string ConditionClaimMission
	{
		 get { } //Length: 0
	}

	public TutorialPhase ConditionCompletePhase
	{
		 get { } //Length: 0
	}

	public TutorialPlace ConditionCompletePlace
	{
		 get { } //Length: 0
	}

	public IConditionTutorialCard ConditionExistCard
	{
		 get { } //Length: 0
	}

	public GameMode ConditionGameMode
	{
		 get { } //Length: 0
	}

	public GuildRoleAction ConditionGuildRole
	{
		 get { } //Length: 0
	}

	public bool ConditionIsAvailableGuildWars
	{
		 get { } //Length: 0
	}

	public bool ConditionIsChampion
	{
		 get { } //Length: 0
	}

	public bool ConditionIsCheckAutoChampions
	{
		 get { } //Length: 0
	}

	public bool ConditionIsCurrentWarChampion
	{
		 get { } //Length: 0
	}

	public bool ConditionIsHaveGuild
	{
		 get { } //Length: 0
	}

	public int ConditionLastStage
	{
		 get { } //Length: 0
	}

	public string ConditionNotClaimedMission
	{
		 get { } //Length: 0
	}

	public string ConditionNotCompleteMission
	{
		 get { } //Length: 0
	}

	public IConfigTutorialStep ConditionNotSkipStep
	{
		 get { } //Length: 0
	}

	public TutorialPhase ConditionPhase
	{
		 get { } //Length: 0
	}

	public TutorialPlace ConditionPlace
	{
		 get { } //Length: 0
	}

	public int ConditionRank
	{
		 get { } //Length: 0
	}

	public int ConditionStage
	{
		 get { } //Length: 0
	}

	public TutorialStepCustomCondition CustomConditionType
	{
		 get { } //Length: 0
	}

	public IConfigTutorialCustomLogic CustomLogic
	{
		 get { } //Length: 0
	}

	public Vector2 InfoPosition
	{
		 get { } //Length: 0
	}

	public string InfoText
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigTutorialItem> Items
	{
		 get { } //Length: 0
	}

	public LockFeature LockFeature
	{
		 get { } //Length: 0
	}

	public bool LongTapEnabled
	{
		 get { } //Length: 0
	}

	public bool PressToComplete
	{
		 get { } //Length: 0
	}

	public bool ResetAll
	{
		 get { } //Length: 0
	}

	public Vector3 ScaleOverride
	{
		 get { } //Length: 0
	}

	public float ShowDelay
	{
		 get { } //Length: 0
	}

	public bool SkipInNoItems
	{
		 get { } //Length: 0
	}

	public int SkipStep
	{
		 get { } //Length: 0
	}

	public Vector2 TooltipPosition
	{
		 get { } //Length: 0
	}

	public string TooltipText
	{
		 get { } //Length: 0
	}

	public bool get_BattlePause() { }

	public float get_BattlePauseDelay() { }

	public RenderMode get_CanvasMode() { }

	public bool get_CompleteAllIfNotError() { }

	public IReadOnlyList<String> get_ConditionAutoEquipDecks() { }

	public int get_ConditionBattleTurn() { }

	public IConditionTutorialCards get_ConditionCards() { }

	public bool get_ConditionCheckIsBanned() { }

	public string get_ConditionClaimMission() { }

	public TutorialPhase get_ConditionCompletePhase() { }

	public TutorialPlace get_ConditionCompletePlace() { }

	public IConditionTutorialCard get_ConditionExistCard() { }

	public GameMode get_ConditionGameMode() { }

	public GuildRoleAction get_ConditionGuildRole() { }

	public bool get_ConditionIsAvailableGuildWars() { }

	public bool get_ConditionIsChampion() { }

	public bool get_ConditionIsCheckAutoChampions() { }

	public bool get_ConditionIsCurrentWarChampion() { }

	public bool get_ConditionIsHaveGuild() { }

	public int get_ConditionLastStage() { }

	public string get_ConditionNotClaimedMission() { }

	public string get_ConditionNotCompleteMission() { }

	public IConfigTutorialStep get_ConditionNotSkipStep() { }

	public TutorialPhase get_ConditionPhase() { }

	public TutorialPlace get_ConditionPlace() { }

	public int get_ConditionRank() { }

	public int get_ConditionStage() { }

	public TutorialStepCustomCondition get_CustomConditionType() { }

	public IConfigTutorialCustomLogic get_CustomLogic() { }

	public Vector2 get_InfoPosition() { }

	public string get_InfoText() { }

	public IReadOnlyList<IConfigTutorialItem> get_Items() { }

	public LockFeature get_LockFeature() { }

	public bool get_LongTapEnabled() { }

	public bool get_PressToComplete() { }

	public bool get_ResetAll() { }

	public Vector3 get_ScaleOverride() { }

	public float get_ShowDelay() { }

	public bool get_SkipInNoItems() { }

	public int get_SkipStep() { }

	public Vector2 get_TooltipPosition() { }

	public string get_TooltipText() { }

}

