namespace BlackDeck;

[NullableContext(1)]
public interface IBattleCardState
{

	public AttackTypes AttackTypeModified
	{
		 get { } //Length: 0
	}

	public BigNumber BuffPower
	{
		 get { } //Length: 0
	}

	public BigNumber CausedDamage
	{
		 get { } //Length: 0
	}

	public BigNumber DeckPower
	{
		 get { } //Length: 0
	}

	public BigNumber Evasion
	{
		 get { } //Length: 0
	}

	public bool HasBossShield
	{
		 get { } //Length: 0
	}

	public bool HasBossShieldEffect
	{
		 get { } //Length: 0
	}

	public bool HasFocus
	{
		 get { } //Length: 0
	}

	public bool HasGodPhaseOut
	{
		 get { } //Length: 0
	}

	public bool HasPhaseOut
	{
		 get { } //Length: 0
	}

	public bool HasPiercing
	{
		 get { } //Length: 0
	}

	public bool HasRogueDagger
	{
		 get { } //Length: 0
	}

	public bool HasShield
	{
		 get { } //Length: 0
	}

	public bool HasStealth
	{
		 get { } //Length: 0
	}

	public bool HasTrample
	{
		 get { } //Length: 0
	}

	public bool IsCanAttack
	{
		 get { } //Length: 0
	}

	public bool IsCanBeResurrected
	{
		 get { } //Length: 0
	}

	public bool IsDead
	{
		 get { } //Length: 0
	}

	public bool IsEvasion
	{
		 get { } //Length: 0
	}

	public bool IsPriorityTarget
	{
		 get { } //Length: 0
	}

	public bool IsReady
	{
		 get { } //Length: 0
	}

	public bool IsRogueMark
	{
		 get { } //Length: 0
	}

	public bool IsSummonInProgress
	{
		 get { } //Length: 0
	}

	public bool IsVisualEffectsInProgress
	{
		 get { } //Length: 0
	}

	public IBattleCard LastAttackedCard
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IBattleCard LastAttackedTarget
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IBattleCard LastAttackingCard
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IConfigAbilityModifyAttackPattern ModifyAttackEffect
	{
		 get { } //Length: 0
	}

	public BigNumber ReceivedDamage
	{
		 get { } //Length: 0
	}

	public int ResurrectTurnUi
	{
		 get { } //Length: 0
	}

	public BattleCardStateType StateType
	{
		 get { } //Length: 0
	}

	public BigNumber StrengthCurrent
	{
		 get { } //Length: 0
	}

	public BigNumber StrengthMax
	{
		 get { } //Length: 0
	}

	public BigNumber StrengthModified
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBattleCardEffect> SuppressedEffects
	{
		 get { } //Length: 0
	}

	public BigNumber TakenDamage
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBattleCardEffect> TransformativeEffects
	{
		 get { } //Length: 0
	}

	public void AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source) { }

	public IBattleCardAbilityBase AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source, IBattleCardEffect effectDistribute) { }

	public void AddCausedDamage(BigNumber damage) { }

	public void AddEffect(IBattleCardEffect effect, out bool isBlock) { }

	public IBattleCardDamageInfo AddEffects(List<IBattleCardEffect> effects) { }

	public void AddReceivedDamage(BigNumber damage) { }

	public void AddTransformativeEffect(IBattleCardEffect effect) { }

	public BigNumber ApplyEffect(IBattleCardEffect effect, bool triggerInvoke = true) { }

	public void CheckPhaseOut(AbilityPhaseOutType phaseOutType) { }

	public void CheckResurrect() { }

	public void ClearAbility() { }

	public UniTask Dead(bool delay = true, bool exile = false, bool stealth = false, bool shakeUI = true) { }

	public void EffectTurnCompleted(AbilityDurationType durationType) { }

	public void EnableRogueMark(bool isEnabled) { }

	public void ForceWaitCounterApply(int count = 1) { }

	public AttackTypes get_AttackTypeModified() { }

	public BigNumber get_BuffPower() { }

	public BigNumber get_CausedDamage() { }

	public BigNumber get_DeckPower() { }

	public BigNumber get_Evasion() { }

	public bool get_HasBossShield() { }

	public bool get_HasBossShieldEffect() { }

	public bool get_HasFocus() { }

	public bool get_HasGodPhaseOut() { }

	public bool get_HasPhaseOut() { }

	public bool get_HasPiercing() { }

	public bool get_HasRogueDagger() { }

	public bool get_HasShield() { }

	public bool get_HasStealth() { }

	public bool get_HasTrample() { }

	public bool get_IsCanAttack() { }

	public bool get_IsCanBeResurrected() { }

	public bool get_IsDead() { }

	public bool get_IsEvasion() { }

	public bool get_IsPriorityTarget() { }

	public bool get_IsReady() { }

	public bool get_IsRogueMark() { }

	public bool get_IsSummonInProgress() { }

	public bool get_IsVisualEffectsInProgress() { }

	public IBattleCard get_LastAttackedCard() { }

	public IBattleCard get_LastAttackedTarget() { }

	public IBattleCard get_LastAttackingCard() { }

	public IConfigAbilityModifyAttackPattern get_ModifyAttackEffect() { }

	public BigNumber get_ReceivedDamage() { }

	public int get_ResurrectTurnUi() { }

	public BattleCardStateType get_StateType() { }

	public BigNumber get_StrengthCurrent() { }

	public BigNumber get_StrengthMax() { }

	public BigNumber get_StrengthModified() { }

	public IReadOnlyList<IBattleCardEffect> get_SuppressedEffects() { }

	public BigNumber get_TakenDamage() { }

	public IReadOnlyList<IBattleCardEffect> get_TransformativeEffects() { }

	public IReadOnlyList<IBattleCardAbilityBase> GetAbilities() { }

	public IReadOnlyList<IBattleCardAbilityBase> GetAbilitiesByType(AbilityType type) { }

	public BigNumber GetBalance(BigNumber damage, BigNumber oppositeMinHp) { }

	public IReadOnlyList<IBattleCardEffect> GetEffectByType(AbilityType type) { }

	public IReadOnlyList<IBattleCardEffect> GetEffects() { }

	public BigNumber GetStatsValue(AbilityStatsType statsType, bool startValue = false) { }

	public List<String> GetTags() { }

	public BattleCardEffectBoostType IsAbilityHaveModifier(IBattleCardAbilityBase ability) { }

	public bool IsActiveStealthFX() { }

	public bool IsSecondWindAvailable() { }

	public bool IsWorkingAbility(IBattleCardAbilityBase ability) { }

	public BigNumber MaxDamage(BigNumber value) { }

	public BigNumber MaxHeal(BigNumber value) { }

	public void set_LastAttackedCard(IBattleCard value) { }

	public void set_LastAttackedTarget(IBattleCard value) { }

	public void set_LastAttackingCard(IBattleCard value) { }

	public void SetStateType(BattleCardStateType state, bool waitCounter = false, bool force = false) { }

	public void Setup(IBattleCardState state) { }

	public void Setup(BigNumber powerStart, BigNumber powerMax) { }

	public void Setup(IConfigCard config, BigNumber deckPower, BigNumber powerStart, BigNumber causedDamage = null) { }

	public void SetupBalance(BigNumber balance) { }

	public bool TryGetDistributedAbility(IBattleCardEffect effect, out IBattleCardAbilityBase ability) { }

	public void TurnCompleted() { }

	public void UpdateCardState(bool executeTrigger = false) { }

	public void UpdateUI() { }

	public void UseAbilityFX() { }

}

