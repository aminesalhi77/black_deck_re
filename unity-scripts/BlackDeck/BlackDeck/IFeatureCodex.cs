using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCodex : IFeature
{
	event Action OnCodexChanged;

	IEnumerable<IConfigCard> GetAllCards();

	IEnumerable<IConfigCard> GetCardsByFraction(ConfigEnums.FractionType fraction);

	int GetFoundCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None);

	int GetNewCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None);

	IEnumerable<IDataModelMission> GetProgressMissionsToCollect();

	int GetNotClaimRewardCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None);

	int GetTotalCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None);

	bool IsCardFound(string cardId);

	bool IsCardNew(string cardId);

	UniTask MarkAsSeen(string cardId, Action action, CancellationToken token);

	IReadOnlyList<IDataModelItem> GetCardReward(string cardId);

	bool IsCardReward(string cardId);

	UniTask<IReadOnlyList<IDataModelItem>> ClaimReward(string cardId, CancellationToken token);

	UniTask<bool> RefreshFoundCards(CancellationToken token);
}
