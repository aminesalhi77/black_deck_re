using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IBattleCardState
{
	ConfigEnums.AttackTypes AttackTypeModified { get; }

	BigNumber DeckPower { get; }

	BigNumber StrengthMax { get; }

	BigNumber StrengthCurrent { get; }

	BigNumber ReceivedDamage { get; }

	BigNumber CausedDamage { get; }

	ConfigEnums.BattleCardStateType StateType { get; }

	IReadOnlyList<IBattleCardEffect> TransformativeEffects { get; }

	IReadOnlyList<IBattleCardEffect> SuppressedEffects { get; }

	int ResurrectTurnUi { get; }

	bool IsReady { get; }

	bool IsDead { get; }

	bool IsCanAttack { get; }

	bool HasBossShield { get; }

	bool HasBossShieldEffect { get; }

	bool HasPhaseOut { get; }

	bool HasGodPhaseOut { get; }

	bool HasShield { get; }

	bool HasPiercing { get; }

	bool HasFocus { get; }

	bool HasTrample { get; }

	bool HasRogueDagger { get; }

	bool IsPriorityTarget { get; }

	bool HasStealth { get; }

	bool IsCanBeResurrected { get; }

	bool IsEvasion { get; }

	IConfigAbilityModifyAttackPattern ModifyAttackEffect { get; }

	BigNumber StrengthModified { get; }

	BigNumber TakenDamage { get; }

	BigNumber BuffPower { get; }

	BigNumber Evasion { get; }

	bool IsVisualEffectsInProgress { get; }

	bool IsSummonInProgress { get; }

	bool IsRogueMark { get; }

	IBattleCard LastAttackedCard { get; set; }

	IBattleCard LastAttackingCard { get; set; }

	IBattleCard LastAttackedTarget { get; set; }

	void SetupBalance(BigNumber balance);

	void Setup(BigNumber powerStart, BigNumber powerMax);

	void Setup(IBattleCardState state);

	void Setup(IConfigCard config, BigNumber deckPower, BigNumber powerStart, BigNumber causedDamage = default(BigNumber));

	void AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source);

	IBattleCardAbilityBase AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source, IBattleCardEffect effectDistribute);

	void ClearAbility();

	List<string> GetTags();

	bool IsWorkingAbility(IBattleCardAbilityBase ability);

	IReadOnlyList<IBattleCardEffect> GetEffects();

	IReadOnlyList<IBattleCardEffect> GetEffectByType(ConfigEnums.AbilityType type);

	ConfigEnums.BattleCardEffectBoostType IsAbilityHaveModifier(IBattleCardAbilityBase ability);

	IReadOnlyList<IBattleCardAbilityBase> GetAbilities();

	IReadOnlyList<IBattleCardAbilityBase> GetAbilitiesByType(ConfigEnums.AbilityType type);

	bool TryGetDistributedAbility(IBattleCardEffect effect, out IBattleCardAbilityBase ability);

	void SetStateType(ConfigEnums.BattleCardStateType state, bool waitCounter = false, bool force = false);

	void ForceWaitCounterApply(int count = 1);

	bool IsActiveStealthFX();

	BigNumber GetStatsValue(ConfigEnums.AbilityStatsType statsType, bool startValue = false);

	BigNumber MaxHeal(BigNumber value);

	BigNumber MaxDamage(BigNumber value);

	BigNumber GetBalance(BigNumber damage, BigNumber oppositeMinHp);

	void EffectTurnCompleted(ConfigEnums.AbilityDurationType durationType);

	void TurnCompleted();

	void CheckResurrect();

	void CheckPhaseOut(ConfigEnums.AbilityPhaseOutType phaseOutType);

	void UpdateCardState(bool executeTrigger = false);

	void AddEffect(IBattleCardEffect effect, out bool isBlock);

	IBattleCardDamageInfo AddEffects(List<IBattleCardEffect> effects);

	BigNumber ApplyEffect(IBattleCardEffect effect, bool triggerInvoke = true);

	void UpdateUI();

	void UseAbilityFX();

	void EnableRogueMark(bool isEnabled);

	bool IsSecondWindAvailable();

	UniTask Dead(bool delay = true, bool exile = false, bool stealth = false, bool shakeUI = true);

	void AddReceivedDamage(BigNumber damage);

	void AddCausedDamage(BigNumber damage);

	void AddTransformativeEffect(IBattleCardEffect effect);
}
