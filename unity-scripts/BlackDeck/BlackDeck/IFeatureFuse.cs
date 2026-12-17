using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureFuse : IFeature
{
	event Action<string, int, string> OnSelectedCardChanged;

	IReadOnlyList<IConfigFuseCard> GetAllMainFuses();

	IReadOnlyList<IConfigFuseCard> GetSubFuses(string id);

	void RemoveSelectedCard(List<string> cardIds);

	bool IsFuseReady(string fuseId);

	UniTask Fuse(string fuseId, Action onComplete);

	IReadOnlyList<IConfigCard> GetMainInfo();

	List<IDeckCard> CreateSubCardData(string mainFuseId);

	bool IsLimitedTimeEvent(string mainFuseId);

	bool IsLimitedTimeEvent(IConfigFuseCard fuseConfig);

	TimeSpan GetTimer(string mainFuseId);

	bool IsLimitedEvent(string fuseId);

	int GetLostFuseLimit(string fuseId);

	int GetCountAlertsInFuse();

	void AlertsShowed();

	bool IsPossibleUseCard(IDeckCard card);

	bool IsCardIdSelected(string fuseId, string cardId);

	string GetSelectedCardId(string fuseID, int slotIndex);

	void SelectCard(string fuseId, int slotIndex, string fullCardId);

	FuseCardStatus GetStatus(string fuseId, int slotIndex);

	IDeckCard GetSelectedCard(string fuseId, int slotIndex);

	bool IsCanSelectCard(IDeckCard card, string fuseId, int slotIndex);
}
