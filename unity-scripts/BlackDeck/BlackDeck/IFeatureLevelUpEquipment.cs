using System;

namespace BlackDeck;

public interface IFeatureLevelUpEquipment : IFeature
{
	EUpgradeOption UpgradeOption { get; }

	event Action<IDataLevelUpEquipmentChanged> OnLevelUpEquipmentChanged;

	void LevelUpEquipment(ulong equipmentId, string? cardId, EUpgradeOption upgradeOption);

	float GetMaxPrimaryStatEquipment(int rank, EquipmentSlot slot, EquipmentAttributeType type);

	int GetPriceLevelUpEquipment(IDataModelEquipment equipment);

	float GetMaxPrimaryStatEquipment(IDataModelEquipment equipment);

	bool IsCanLevelUpForCoins(IDataModelEquipment equipment);

	float GetLevelUpEquipmentValue(IDataModelEquipment equipment);

	bool IsEquipementAtMaxLevel(IDataModelEquipment equipment);

	int AttributeLevelUnlock(IDataModelEquipment equipment, int attributeIndex);

	IDataModelEquipment GetEquipmentUpgradeLevel(IDataModelEquipment equipment, int level);

	string GetChanceKey(IDataModelEquipment equipment);
}
