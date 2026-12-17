namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureLevelUpEquipment : FeatureBase, IFeatureLevelUpEquipment, IFeature
{
	[CompilerGenerated]
	private Action<IDataLevelUpEquipmentChanged> OnLevelUpEquipmentChanged; //Field offset: 0x10
	[CompilerGenerated]
	private EUpgradeOption <UpgradeOption>k__BackingField; //Field offset: 0x18

	public override event Action<IDataLevelUpEquipmentChanged> OnLevelUpEquipmentChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public private override EUpgradeOption UpgradeOption
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FeatureLevelUpEquipment() { }

	[CompilerGenerated]
	public override void add_OnLevelUpEquipmentChanged(Action<IDataLevelUpEquipmentChanged> value) { }

	public override int AttributeLevelUnlock(IDataModelEquipment equipment, int attributeIndex) { }

	[CompilerGenerated]
	public override EUpgradeOption get_UpgradeOption() { }

	public override string GetChanceKey(IDataModelEquipment equipment) { }

	public override IDataModelEquipment GetEquipmentUpgradeLevel(IDataModelEquipment equipment, int level) { }

	public override float GetLevelUpEquipmentValue(IDataModelEquipment equipment) { }

	public override float GetMaxPrimaryStatEquipment(int rank, EquipmentSlot slot, EquipmentAttributeType type) { }

	public override float GetMaxPrimaryStatEquipment(IDataModelEquipment equipment) { }

	public override int GetPriceLevelUpEquipment(IDataModelEquipment equipment) { }

	private void InvokeOnLevelUpEquipmentChanged(IEventBase eventBase) { }

	public override bool IsCanLevelUpForCoins(IDataModelEquipment equipment) { }

	public override bool IsEquipementAtMaxLevel(IDataModelEquipment equipment) { }

	[NullableContext(2)]
	public override void LevelUpEquipment(ulong equipmentId, string cardId, EUpgradeOption upgradeOption) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnLevelUpEquipmentChanged(Action<IDataLevelUpEquipmentChanged> value) { }

	[CompilerGenerated]
	private void set_UpgradeOption(EUpgradeOption value) { }

}

