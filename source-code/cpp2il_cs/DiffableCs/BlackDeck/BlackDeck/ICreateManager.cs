namespace BlackDeck;

[NullableContext(1)]
public interface ICreateManager : ICreateEquipmentManager, ICreateResolverManager, ICreateLootManager
{

	public IReadOnlyList<IDataModelCard> DataCardsLoad(NetworkPlayerDeck deck) { }

	public IReadOnlyList<IBattleDataCardEffect> GetBattleDataCardEffect(IReadOnlyList<IBattleDataCardEffect> cardEffects) { }

	public IReadOnlyList<IBattleDataDeadResult> GetBattleDataDeadResults(IReadOnlyList<IBattleDataDeadResult> deadResults) { }

	public List<IDeckCard> GetCardsFromFuseId(string fuseId) { }

	public IEventTime GetEventTime(DateTime startTime, DateTime endTime) { }

	public IDataModelProgressCampaign GetLevelProgress() { }

	public ITowerCheckpointProgress GetTowerProgress(int startFloor) { }

	public void RemoveAllItems(ref IReadOnlyList<IDataModelItem>& items, GameItemType type) { }

}

