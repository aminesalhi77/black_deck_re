using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureGods : IFeature
{
	IReadOnlyList<IDeckCard> Cards { get; }

	IEnumerable<IDeckCard> Gods { get; }

	IEnumerable<IDeckCard> Altars { get; }

	event Action<IDeckCard> OnCardChanged;

	event Action OnCardsChanged;

	event Action OnShardsChanged;

	int GetUnlockPrice(string cardName);

	int GetShardCount(string cardName);

	string GetShardNameText(string cardImage, bool isGod);

	string GetNotCollectedText(string cardName, string cardImage, bool isGod);

	IConfigCard GetCardConfigFromShardId(string shardId, bool isGod);

	UniTask LevelUp(IDeckCard dataDeckCard, CancellationToken token);

	int GetPromoteStrength(IDeckCard deckCard);

	int GetPromoteAbilityLevel(IDeckCard deckCard, ConfigEnums.AbilitySlot slot);

	int GetPromotePrice(IDeckCard deckCard);

	bool CheckPromotePrice(IDeckCard deckCard);

	int GetPromoteReward(IDeckCard deckCard);

	bool CheckLevelUpPrice(IDeckCard deckCard);

	int GetLevelUpPrice(IDeckCard deckCard);

	int GetLevelUpReward(IDeckCard deckCard);

	void RequestFoundCardChange(ConfigEnums.CardTypes cardType = ConfigEnums.CardTypes.None);

	void RequestFoundCardChange(IDeckCard deckCard);

	int GetGodsDeckBuilderAlerts();

	bool IsLevelUpAlert(IDeckCard deckCard);

	bool IsLevelUpNotification(IDeckCard deckCard);

	bool IsPromoteNotification(IDeckCard deckCard);

	void RefreshLevelUpAlerts();

	bool CheckAlreadyAttacked();

	string GetCardSpriteStatic(string cardImage);
}
