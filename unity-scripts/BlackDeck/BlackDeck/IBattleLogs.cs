using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace BlackDeck;

public interface IBattleLogs
{
	bool BossInLevel { get; set; }

	BigNumber StartDeckPowerAlly { get; set; }

	BigNumber StartDeckPowerEnemy { get; set; }

	int AllyDeckCardsCount { get; }

	int AllyDeckEquipedCardsCount { get; }

	int AllyDeckEquipAmount { get; }

	double AllyDeckBasePower { get; }

	double AllyDeckNonEquipPower { get; }

	void AddStartGuildBossCards(IReadOnlyList<IBattleCard> startCards);

	void AddGuildBossCard(IBattleCard card);

	void SetTurnEntered(IBattleCard inCard, ConfigEnums.BattleTeamType team, int turn);

	void OnCardApplyEffect(IBattleCardEffect effect);

	void OnCardAttack(IBattleCard attackCard, IBattleCard defendCard);

	void OnCardDead(IBattleCard card, int turnNumber);

	void OnCardRevived(IBattleCard card);

	IReadOnlyList<IBattleDataDeadResult> GetDeadEnemyCards();

	IReadOnlyList<IBattleCardEffect> GetCardsAppliedEffects();

	JObject GetCardsDeckObject(ConfigEnums.BattleTeamType battleTeamType);

	Dictionary<string, object> GenerateBattleLog(IReadOnlyList<IBattleCard> friendsCards, IReadOnlyList<IBattleCard> enemiesCards);

	bool HaveDeadCards(ConfigEnums.BattleTeamType teamType);

	int FoilCards(ConfigEnums.BattleTeamType teamType);

	int MinimumCardLevel(ConfigEnums.BattleTeamType teamType);
}
