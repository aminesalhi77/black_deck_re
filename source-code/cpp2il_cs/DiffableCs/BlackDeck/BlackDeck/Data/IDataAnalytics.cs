namespace BlackDeck.Data;

[NullableContext(1)]
public interface IDataAnalytics
{

	public void ArenaDefenseResult(IDataModelArenaLog data, string listId) { }

	public void AvailableMails() { }

	public void BattlePassChestUnlock(IGameRandom random) { }

	public void BattlePassLevelUp() { }

	public void BattlePassStats() { }

	public void ConsecutiveDays() { }

	public void CurrentSegment(string current) { }

	public void EquipmentSold(int amoutCoins, List<IDataModelEquipment> dataEquipments) { }

	public void EventPointsIncome(string eventId, int pointsCount, SourceData source) { }

	public void GodsCollectionStats() { }

	public void LogCardSlotPurchased(int amount) { }

	public void LogErrorWithDescription(string message, string description, Exception exception, String[] tags) { }

	public void LogNetworkErrorWithDescription(string message, string description, Exception exception, String[] tags) { }

	public void LogServerScriptError(string message, string description, Exception exception, String[] tags) { }

	public void LogWaringWithDescription(string message, string description, Exception exception, String[] tags) { }

	public void MailClaim(IDataModelLetter mail, SourceData source) { }

	public void MailNew(IDataModelLetter mail, SourceData source) { }

	public void MissionCompleted(IConfigMission configMission) { }

	public void OnLogin(LoginSourceType source, IAuthProvider provider, bool created) { }

	public void PitCardEquipUnequip(IDeckCard card, int slotIndex, int slotLevel, int timeToLevelUp, bool isEquip, int timeFromPrevious) { }

	public void SendBuildNumberChanged(int buildNumber, int platform) { }

	public void SendEnvironmentChanged(int environmentIndex, string environment, int platform) { }

	public void TriggerOffer(IOfferConfig config) { }

	public void UserSegmentChange(IReadOnlyList<String> segments) { }

}

