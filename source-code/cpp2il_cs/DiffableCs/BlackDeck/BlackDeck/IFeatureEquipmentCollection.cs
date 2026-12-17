namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureEquipmentCollection : IFeature
{

	public event Action<IReadOnlyList`1<IDataModelEquipment>, IReadOnlyList`1<IDataModelEquipment>, String, Boolean, EquipUnEquipEquipmentEventSource> OnEquipUnEquipEquipmentChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<IDataModelEquipment> OnRemovedNewBadgeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnSellEquipments
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IReadOnlyCollection<IDataModelEquipment> Equipments
	{
		 get { } //Length: 0
	}

	public int FreeSlots
	{
		 get { } //Length: 0
	}

	public bool IsFullSlots
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnEquipUnEquipEquipmentChanged(Action<IReadOnlyList`1<IDataModelEquipment>, IReadOnlyList`1<IDataModelEquipment>, String, Boolean, EquipUnEquipEquipmentEventSource> value) { }

	[CompilerGenerated]
	public void add_OnRemovedNewBadgeChanged(Action<IDataModelEquipment> value) { }

	[CompilerGenerated]
	public void add_OnSellEquipments(Action value) { }

	public UniTask AutoEquipEquipment(string cardId, IReadOnlyList<IDataModelEquipment> autoEquipments, EquipUnEquipEquipmentEventSource source, CancellationToken token) { }

	public UniTask AutoEquipEquipments(IReadOnlyDictionary<String, IReadOnlyList`1<IDataModelEquipment>> cardsEquipments, EquipUnEquipEquipmentEventSource source, CancellationToken token) { }

	public bool CanAutoEquipBest(string cardId, out IReadOnlyList<IDataModelEquipment>& autoEquipments) { }

	public bool CanAutoEquipBestInEmptySlots(IReadOnlyList<String> cardIds, out Dictionary<String, IReadOnlyList`1<IDataModelEquipment>>& autoEquipments) { }

	public bool CanAutoEquipUndo(string cardId) { }

	[NullableContext(2)]
	public UniTask EquipUnEquipEquipment(IDataModelEquipment equipID, IDataModelEquipment unEquipID, string cardId, bool isDestroy) { }

	public IReadOnlyCollection<IDataModelEquipment> get_Equipments() { }

	public int get_FreeSlots() { }

	public bool get_IsFullSlots() { }

	public IReadOnlyList<ValueTuple`2<String, List`1<IDataModelEquipment>>> GetAllSetsEquipmentsInCard(IDeckCard card) { }

	public IReadOnlyList<IConfigSetEquipment> GetAllSetsInCard(IDeckCard card) { }

	public IReadOnlyList<IConfigSetEquipment> GetAllSetsInfo() { }

	public string GetAttributeShortName(IDataModelEquipment equipment, IDataModelEquipmentAttribute attribute) { }

	public IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(string cardId) { }

	public IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(IDeckCard card) { }

	public string GetIconName(IDataModelEquipment dataEquipment) { }

	public int GetSellPriceEquipment(IDataModelEquipment equipment) { }

	public Color GetSetColor(IDataModelEquipment dataEquipment) { }

	public IConfigSetEquipment GetSetConfig(string setId) { }

	public string GetSetIconName(IDataModelEquipment dataEquipment) { }

	public string GetSetName(IDataModelEquipment dataEquipment) { }

	public bool IsCardSlotUnLocked(IDeckCard card, EquipmentSlot slot) { }

	public bool IsNotHeroSetEffects(IDeckCard card, string tag) { }

	public bool IsNotStackSetEffects(IDeckCard card, IDataModelEquipment equipment, out string tag) { }

	[CompilerGenerated]
	public void remove_OnEquipUnEquipEquipmentChanged(Action<IReadOnlyList`1<IDataModelEquipment>, IReadOnlyList`1<IDataModelEquipment>, String, Boolean, EquipUnEquipEquipmentEventSource> value) { }

	[CompilerGenerated]
	public void remove_OnRemovedNewBadgeChanged(Action<IDataModelEquipment> value) { }

	[CompilerGenerated]
	public void remove_OnSellEquipments(Action value) { }

	public void RemoveNewEquipmentBadge(IDataModelEquipment equipment) { }

	public void ResetAutoEquipUndo(string cardId) { }

	public void ResetAutoEquipUndo() { }

	public void SellEquipments(List<IDataModelEquipment> equipments) { }

	public UniTask UndoAutoEquipEquipment(string cardId, EquipUnEquipEquipmentEventSource source, CancellationToken token) { }

	public UniTask UndoAutoEquipEquipments(IReadOnlyList<String> cardIds, EquipUnEquipEquipmentEventSource source, CancellationToken token) { }

	public UniTask UnEquipAllEquipment(IDeckCard card, CancellationToken token) { }

}

