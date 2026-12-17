using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelLiveOps
{
	LiveOpsStatus Status { get; }

	bool IsActiveStatus { get; }

	IReadOnlyList<IDataModelItem> Rewards { get; }

	int Points { get; }

	int Position { get; }

	bool IsNew { get; }

	bool IsAnnounced { get; }

	bool IsNeedStartedPopup { get; }

	bool IsNeedEndedPopup { get; }

	bool IsClaimed { get; }

	long UpdateTime { get; }

	long TriggeredTime { get; }

	long ShopRefreshTime { get; }
}
