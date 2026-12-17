using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace BlackDeck.Data;

public class BattleLogs : IBattleLogs
{
	private class BattleStats : IBattleStats
	{
		public int TurnEntered { get; set; }

		public int Attacked { get; set; }

		public int WasAttacked { get; set; }

		public bool CardWasDead { get; set; }

		public bool WasRevived { get; set; }

		public int TurnWhenDied { get; set; }

		public List<string> LastAttackingCardTags { get; set; }
	}

	private class DeadResult : IBattleDataDeadResult
	{
		public string CardConfigId { get; set; }

		public IReadOnlyList<string> LastAttackingCardTags { get; set; }

		public int TurnWhenDied { get; set; }

		public DeadResult(IBattleCard card, IReadOnlyList<string> lastAttackingCardTags, int turnWhenDied)
		{
		}
	}

	private readonly DateTime _battleStartTime;

	private readonly Dictionary<IBattleCard, BattleStats> _friendsCardsStats;

	private readonly Dictionary<IBattleCard, BattleStats> _enemiesCardsStats;

	private readonly List<IBattleCardEffect> _appliedEffect;

	private ConfigEnums.GameMode _gameMode;

	private BigNumber _allDeckBasePower;

	public bool BossInLevel { get; set; }

	public BigNumber StartDeckPowerAlly { get; set; }

	public BigNumber StartDeckPowerEnemy { get; set; }

	public int AllyDeckCardsCount { get; }

	public int AllyDeckEquipedCardsCount { get; }

	public int AllyDeckEquipAmount { get; }

	public double AllyDeckNonEquipPower { get; }

	public double AllyDeckBasePower => 0.0;

	public BattleLogs(IReadOnlyList<IBattleCard> startCardsAlly, IReadOnlyList<IBattleCard> startCardsEnemy, bool sendAnalytics, ConfigEnums.GameMode mode)
	{
	}

	public void AddStartGuildBossCards(IReadOnlyList<IBattleCard> startCards)
	{
	}

	public void AddGuildBossCard(IBattleCard card)
	{
	}

	public void SetTurnEntered(IBattleCard inCard, ConfigEnums.BattleTeamType team, int turn)
	{
	}

	public void OnCardApplyEffect(IBattleCardEffect effect)
	{
	}

	public void OnCardAttack(IBattleCard attackCard, IBattleCard defendCard)
	{
	}

	public void OnCardDead(IBattleCard card, int turnNumber)
	{
	}

	public void OnCardRevived(IBattleCard card)
	{
	}

	public IReadOnlyList<IBattleCardEffect> GetCardsAppliedEffects()
	{
		return null;
	}

	public IReadOnlyList<IBattleDataDeadResult> GetDeadEnemyCards()
	{
		return null;
	}

	public Dictionary<string, object> GenerateBattleLog(IReadOnlyList<IBattleCard> friendsCards, IReadOnlyList<IBattleCard> enemiesCards)
	{
		return null;
	}

	public JObject GetCardsDeckObject(ConfigEnums.BattleTeamType battleTeamType)
	{
		return null;
	}

	private JObject CreateCardsDeckObject(Dictionary<IBattleCard, BattleStats> cardsInDeck)
	{
		return null;
	}

	private JObject CreateCardObject(Dictionary<IBattleCard, BattleStats> cardsInDeck, IBattleCard card)
	{
		return null;
	}

	public int MinimumCardLevel(ConfigEnums.BattleTeamType teamType)
	{
		return 0;
	}

	public bool HaveDeadCards(ConfigEnums.BattleTeamType teamType)
	{
		return false;
	}

	public int FoilCards(ConfigEnums.BattleTeamType teamType)
	{
		return 0;
	}
}
