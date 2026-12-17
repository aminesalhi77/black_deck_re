using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface ICreateManager : ICreateEquipmentManager, ICreateResolverManager, ICreateLootManager
{
	IDataModelProgressCampaign GetLevelProgress();

	IEventTime GetEventTime(DateTime startTime, DateTime endTime);

	void RemoveAllItems(ref IReadOnlyList<IDataModelItem> items, ConfigEnums.GameItemType type);

	List<IDeckCard> GetCardsFromFuseId(string fuseId);

	IReadOnlyList<IDataModelCard> DataCardsLoad(NetworkPlayerDeck deck);

	ITowerCheckpointProgress GetTowerProgress(int startFloor);

	IReadOnlyList<IBattleDataDeadResult> GetBattleDataDeadResults(IReadOnlyList<IBattleDataDeadResult> deadResults);

	IReadOnlyList<IBattleDataCardEffect> GetBattleDataCardEffect(IReadOnlyList<IBattleDataCardEffect> cardEffects);
}
