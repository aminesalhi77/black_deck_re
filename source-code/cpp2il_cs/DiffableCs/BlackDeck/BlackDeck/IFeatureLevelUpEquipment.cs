namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureLevelUpEquipment : IFeature
{

	public event Action<IDataLevelUpEquipmentChanged> OnLevelUpEquipmentChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public EUpgradeOption UpgradeOption
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnLevelUpEquipmentChanged(Action<IDataLevelUpEquipmentChanged> value) { }

	public int AttributeLevelUnlock(IDataModelEquipment equipment, int attributeIndex) { }

	public EUpgradeOption get_UpgradeOption() { }

	public string GetChanceKey(IDataModelEquipment equipment) { }

	public IDataModelEquipment GetEquipmentUpgradeLevel(IDataModelEquipment equipment, int level) { }

	public float GetLevelUpEquipmentValue(IDataModelEquipment equipment) { }

	public float GetMaxPrimaryStatEquipment(int rank, EquipmentSlot slot, EquipmentAttributeType type) { }

	public float GetMaxPrimaryStatEquipment(IDataModelEquipment equipment) { }

	public int GetPriceLevelUpEquipment(IDataModelEquipment equipment) { }

	public bool IsCanLevelUpForCoins(IDataModelEquipment equipment) { }

	public bool IsEquipementAtMaxLevel(IDataModelEquipment equipment) { }

	[NullableContext(2)]
	public void LevelUpEquipment(ulong equipmentId, string cardId, EUpgradeOption upgradeOption) { }

	[CompilerGenerated]
	public void remove_OnLevelUpEquipmentChanged(Action<IDataLevelUpEquipmentChanged> value) { }

}

