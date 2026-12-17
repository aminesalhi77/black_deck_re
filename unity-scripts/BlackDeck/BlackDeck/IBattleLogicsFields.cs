using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IBattleLogicsFields
{
	IReadOnlyList<IBattleCard> GetAlliesCards { get; }

	IReadOnlyList<IBattleCard> GetEnemiesCards { get; }

	IConfigGuildBoss GuildBoss { get; set; }

	IConfigGuildBossDifficulty GuildBossDifficulty { get; set; }

	IBattleCard GuildBossCard { get; }

	long GuildBossDamage { get; }

	long GuildBossStartDamage { get; }

	IBattleCard EnemyAltar { get; }

	IBattleCard AllyAltar { get; }

	int EnemyAltarHP { get; }

	int AllyAltarHP { get; }

	int EnemyAltarStartFullHp { get; }

	int EnemyAltarStartHp { get; }

	int AllyAltarStartHP { get; }

	int AllyAltarResultHP { get; }

	int GetCardsInDeckCount(ConfigEnums.BattleTeamType team);

	int GetNotReadyCardsCount();

	int GetFreePositionCount(ConfigEnums.BattleTeamType team);

	IReadOnlyList<IBattleCard> GetAllCardsOnDesk();

	IReadOnlyList<IBattleCard> GetCardsOnDesk(ConfigEnums.BattleTeamType team);

	IReadOnlyList<IBattleCard> GetCardsInDeck(ConfigEnums.BattleTeamType team);

	IReadOnlyList<IBattleCard> GetRemainingCard(ConfigEnums.BattleTeamType team);

	IReadOnlyList<IBattleCard> GetCardsOnCache(ConfigEnums.BattleTeamType team);

	IReadOnlyDictionary<string, IBattleCard> GetCardsStarted(ConfigEnums.BattleTeamType team);

	IReadOnlyList<IBattleCard> GetKilledCards(ConfigEnums.BattleTeamType team);

	IReadOnlyList<IBattleCard> GetCardsByAttackPattern(IBattleCard attackCard, IBattleCard targetCard);

	IReadOnlyList<IBattleCard> GetCardsByAttackPattern(ConfigEnums.AttackPattern attackPattern, IBattleCard targetCard, int targetsCount);

	int GetMaxPossibleAttackedCards(IBattleCard attackCard);

	ConfigEnums.BattleTeamType SwapTeam(ConfigEnums.BattleTeamType team);

	List<IBattleCard> GetTargets(IBattleCardAbilityBase ability, List<IBattleCard> targets, bool isTrigger);

	void AddCards(IReadOnlyList<IDeckCard> cards, ConfigEnums.BattleTeamType team);

	IReadOnlyList<IBattleCard> GenerateSpecialCards(IReadOnlyList<IDeckCard> cards);

	void DestroySpecialCard(IBattleCard card);

	void ChangeControl(IBattleCard battleCard, Vector3 startPosition);

	void ChangeControl(IBattleCard source, Vector3 sourcePosition, IBattleCard target, Vector3 targetPosition);

	UniTask Summoning(IBattleCardEffect effect, ConfigEnums.BattleTeamType teamType);

	void ClearPosition(IBattleCard card);

	void ClearDeck(ConfigEnums.BattleTeamType team);

	void HideAdResurrectCard();

	bool TryPlaceAdResurrectCard(float delay);

	void CardResurrect(IBattleCard battleCard);

	UniTask<bool> GiveCardGuildBoss(IBattleCard battleCard, bool isForceOnDeskState = false);

	bool TryAddGuildBossDamage(IBattleCard card, BigNumber damage);

	int GetGuildBossAbilityStep();

	int GetGuildBossAbilityCooldown();

	bool IsCardSquare(IBattleCard card);

	IReadOnlyList<IBattleCard> GetGuildBossCards();

	int GetAltarTakenDamage(ConfigEnums.BattleTeamType teamType);

	int GetGodsAbilityStep(ConfigEnums.BattleTeamType teamType);

	void ValidateGodsAbilityStepAlly();

	void ResetGodsAbilityStep(ConfigEnums.BattleTeamType teamType, ConfigEnums.AbilityTriggerType triggerType);

	int GetGodsAbilityCooldown(ConfigEnums.BattleTeamType teamType);

	void ChangeGodsAbilityCooldown(ConfigEnums.BattleTeamType teamType, int amount);

	bool IsGodsAbilityAvailable(ConfigEnums.BattleTeamType teamType);

	void TryAddGodsDamage(IBattleCard card, BigNumber damage, bool isRetaliate = false);

	void HealAltar(ConfigEnums.BattleTeamType teamType, int heal);

	void AllyAltarHPNull();
}
