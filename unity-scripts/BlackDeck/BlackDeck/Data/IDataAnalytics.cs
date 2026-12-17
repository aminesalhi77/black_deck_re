using System;
using System.Collections.Generic;

namespace BlackDeck.Data;

public interface IDataAnalytics
{
	void LogWaringWithDescription(string message, string description, Exception exception, params string[] tags);

	void LogErrorWithDescription(string message, string description, Exception exception, params string[] tags);

	void LogNetworkErrorWithDescription(string message, string description, Exception exception, params string[] tags);

	void LogServerScriptError(string message, string description, Exception exception, params string[] tags);

	void OnLogin(ConfigEnums.LoginSourceType source, IAuthProvider provider, bool created);

	void SendBuildNumberChanged(int buildNumber, int platform);

	void SendEnvironmentChanged(int environmentIndex, string environment, int platform);

	void BattlePassStats();

	void EventPointsIncome(string eventId, int pointsCount, SourceData source);

	void ConsecutiveDays();

	void TriggerOffer(IOfferConfig config);

	void CurrentSegment(string current);

	void UserSegmentChange(IReadOnlyList<string> segments);

	void LogCardSlotPurchased(int amount);

	void BattlePassLevelUp();

	void BattlePassChestUnlock(IGameRandom random);

	void ArenaDefenseResult(IDataModelArenaLog data, string listId);

	void PitCardEquipUnequip(IDeckCard card, int slotIndex, int slotLevel, int timeToLevelUp, bool isEquip, int timeFromPrevious);

	void MailNew(IDataModelLetter mail, SourceData source);

	void AvailableMails();

	void MailClaim(IDataModelLetter mail, SourceData source);

	void MissionCompleted(IConfigMission configMission);

	void EquipmentSold(int amoutCoins, List<IDataModelEquipment> dataEquipments);

	void GodsCollectionStats();
}
