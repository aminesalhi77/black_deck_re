using System;
using System.Collections.Generic;
using System.Threading;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardCollection : IFeature
{
	IReadOnlyList<IDeckCard> Cards { get; }

	int UnitsPoolCount { get; }

	int HeroesPoolCount { get; }

	int MaxUnitsPoolAmount { get; }

	int MaxHeroesPoolAmount { get; }

	bool IsUnitsMaxPool { get; }

	bool IsHeroesMaxPool { get; }

	event Action<IDeckCard, bool> OnCardChanged;

	event Action OnCardsChanged;

	event Action<string> OnCardDestroyed;

	IDeckCard CreateDeckCard(IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool isDead = false);

	IDeckCard CreateDeckCard(string name, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, bool inCage = false, int foilLevel = 0, bool isSupportFoil = true, IDataModelArenaPlayer arenaPlayer = null, string cardId = "", int traitLevel = 0, string? skinId = null);

	IDeckCard CreateDeckCard(IDeckCard inCard);

	IDeckCard CreateDeckCard(IStageCardsConfig inCard);

	IDeckCard CreateDeckCardGuildBoss(IStageCardsConfig inCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy);

	IDeckCard CreateDeckCardGods(string name, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally);

	IDeckCard CreateMaxDeckCardGods(string name, bool isNotCollected);

	IDeckCard CreateDeckCardGods(IDeckCard inCard, bool isNotCollected);

	IDeckCard CreateDeckCardGods(IDataModelCard dataDeckCard, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null);

	IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, IReadOnlyList<string> deadCards, IDataModelArenaPlayer arenaPlayer = null);

	IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null);

	IReadOnlyList<IDeckCard> CreateDeckCardsGods(IReadOnlyList<IDataModelCard> dataDeckCards, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null);

	IDeckCard GetCard(string cardId);

	List<IDeckCard> GetCards(IEnumerable<string> cardIds);

	List<IDeckCard> GetCards(Predicate<IDeckCard> predicate);

	string GetCardLocalizedDescription(IDeckCard card);

	string GetCardLocalizedStory(IDeckCard card);

	string GetCardLocalizedName(IDeckCard card);

	void RemoveNewCardsBadge(IReadOnlyList<IDeckCard> cards = null);

	UniTask UnEquipCardAll(string cardId, ConfigEnums.DeckType deckType, Action onComplete, CancellationToken token);

	string GetListDeckWithCard(string cardId);

	IReadOnlyList<string> GetDeckIds(string cardId);

	bool IsCardInAllDeck(string cardId);

	bool IsCardInSimpleDeck(string cardId);

	bool IsCardInGuildWarDefendDeck(string cardId, bool isCheckFrozen);

	bool IsCardInDeck(string cardId, ConfigEnums.DeckType deckType);

	bool IsUniqueCardInCollection(IDeckCard card, IReadOnlyList<IDeckCard> excludeCards);

	IDeckCard GetCardForCraftExp(IDeckCard targetCard, ICardLevelProgress cardLevelProgress);

	IDeckCard GetCardNextEvolve(IDeckCard targetCard);

	IDeckCard GetCardNextAscension(IDeckCard targetCard);

	IDeckCard GetCardNextEquipmentLevel(IDeckCard targetCard, IDataModelEquipment equipment);

	IDeckCard GetFoilCard(IDeckCard targetCard, int foilLevel);

	IDeckCard GetLevelCapCard(IDeckCard targetCard);

	IDeckCard GetMaxDeckCard(IDeckCard targetCard, int foilLevel);

	IDeckCard GetGodNextLevelUp(IDeckCard targetCard);

	IDeckCard GetGodNextRank(IDeckCard targetCard);

	IDeckCard GetCardWithFakeTraitLevel(IDeckCard targetCard, int traitLevel);

	IDeckCard GetFakeCard(IDataModelCard card, int traitLevel, string cardSkinId, int cardSkinLevel, bool isSkinSelected);

	UniTask SetFavoriteCard(string cardId, CancellationToken token);

	CardDisabledState GetDisableState(IDeckCard deckCard, bool isDisabled);

	IExpCard GetResourceCard(ConfigEnums.ResourceType resourceType, int amount);
}
