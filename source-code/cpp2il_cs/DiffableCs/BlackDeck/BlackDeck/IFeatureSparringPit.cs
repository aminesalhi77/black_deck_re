namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureSparringPit : IFeature
{

	public event Action OnCardsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnUpgraded
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardsChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnUpgraded(Action value) { }

	public bool CheckSlotUpgrade(int slotIndex) { }

	public void EquipUnEquipCardInSlot(int slotIndex, IDeckCard card, Action callBack) { }

	public int GetAlertCount() { }

	public float GetCardProgress(IDeckCard card) { }

	public IDataModelSparringPitSlot GetSlot(int slotIndex) { }

	public IDeckCard GetSlotCard(int slotIndex) { }

	public int GetSlotCount() { }

	public TimeSpan GetSlotLeftTimeForLevelUp(int slotIndex, IDeckCard card) { }

	public int GetSlotMaxLevel() { }

	public float GetSlotProgress(int slotIndex, IDeckCard card, out bool isLevelUpState) { }

	public int GetSlotSpeed(int slotIndex, IDeckCard card) { }

	public int GetSlotSpeedAfterUpgrade(int slotIndex, IDeckCard card) { }

	public int GetSlotUpgradePrice(int slotIndex) { }

	public bool IsEquipCardAnySlot(IDeckCard card) { }

	public bool IsSlotUpgradeLocked(int slotIndex) { }

	public UniTask LevelUpCardInSlot(int slotIndex, IDeckCard card) { }

	[CompilerGenerated]
	public void remove_OnCardsChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnUpgraded(Action value) { }

	public void SendStartAnalytics() { }

	public UniTask UpgradeSlot(int slotIndex) { }

}

