using System;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureSparringPit : IFeature
{
	event Action OnUpgraded;

	event Action OnCardsChanged;

	int GetSlotCount();

	bool IsSlotUpgradeLocked(int slotIndex);

	IDeckCard GetSlotCard(int slotIndex);

	float GetCardProgress(IDeckCard card);

	float GetSlotProgress(int slotIndex, IDeckCard card, out bool isLevelUpState);

	IDataModelSparringPitSlot GetSlot(int slotIndex);

	TimeSpan GetSlotLeftTimeForLevelUp(int slotIndex, IDeckCard card);

	bool CheckSlotUpgrade(int slotIndex);

	int GetSlotUpgradePrice(int slotIndex);

	int GetSlotMaxLevel();

	int GetSlotSpeed(int slotIndex, IDeckCard card);

	int GetSlotSpeedAfterUpgrade(int slotIndex, IDeckCard card);

	UniTask UpgradeSlot(int slotIndex);

	UniTask LevelUpCardInSlot(int slotIndex, IDeckCard card);

	void EquipUnEquipCardInSlot(int slotIndex, IDeckCard card, Action callBack);

	bool IsEquipCardAnySlot(IDeckCard card);

	int GetAlertCount();

	void SendStartAnalytics();
}
