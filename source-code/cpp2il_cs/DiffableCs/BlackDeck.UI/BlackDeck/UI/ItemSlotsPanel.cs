namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ItemSlotsPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		[Nullable(0)]
		public Slot slot; //Field offset: 0x10

		public <>c__DisplayClass38_0() { }

		[NullableContext(0)]
		internal bool <UpdateSlots>b__0(IConfigEquipmentLockSlot l) { }

		[NullableContext(0)]
		internal bool <UpdateSlots>b__1(IDataModelEquipment e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		[NullableContext(0)]
		internal bool <StartSetsAnimation>b__0(Slot s) { }

	}

	[NullableContext(0)]
	internal class Slot
	{
		public EquipmentSlot slot; //Field offset: 0x10
		[Nullable(1)]
		public ItemSlot itemSlot; //Field offset: 0x18

		public Slot() { }

	}

	public const float SetsAnimationLongDelay = 5; //Field offset: 0x0
	public const float SetsAnimationDelay = 2; //Field offset: 0x0
	[SerializeField]
	private Slot[] slots; //Field offset: 0x30
	[SerializeField]
	private SetsInfo setsInfo; //Field offset: 0x38
	[SerializeField]
	private GameObject autoEquipBlockState; //Field offset: 0x40
	[SerializeField]
	private GameObject autoEquipState; //Field offset: 0x48
	[SerializeField]
	private GameObject autoEquipUndoState; //Field offset: 0x50
	[SerializeField]
	private GameObject autoEquipNotificationState; //Field offset: 0x58
	[SerializeField]
	private GameObject unEquipAllButton; //Field offset: 0x60
	[SerializeField]
	private RectTransform autoEquipRect; //Field offset: 0x68
	[SerializeField]
	private RectTransform emptyAnimationStart; //Field offset: 0x70
	[SerializeField]
	private RectTransform emptyAnimationEnd; //Field offset: 0x78
	[SerializeField]
	private RectTransform setsContentRectTransform; //Field offset: 0x80
	[SerializeField]
	private float setsContentRight; //Field offset: 0x88
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x90
	private IFeatureRank _featureRank; //Field offset: 0x98
	private IDeckCard _deckCard; //Field offset: 0xA0
	private bool _isArtifactsLocked; //Field offset: 0xA8
	private bool _isEmptyTapped; //Field offset: 0xA9
	private Dictionary<ItemSlot, EquipmentSlot> _slotByItemCache; //Field offset: 0xB0
	private IReadOnlyList<IDataModelEquipment> _autoEquipments; //Field offset: 0xB8
	private bool _isCanAutoEquipBest; //Field offset: 0xC0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	private readonly List<ValueTuple`2<String, List`1<ItemSlot>>> _setsAnimation; //Field offset: 0xC8
	private Sequence _setsAnimationSequence; //Field offset: 0xD0
	private int _setsAnimationIndex; //Field offset: 0xD8
	private bool _isSetupSetsInfo; //Field offset: 0xDC
	private bool _isAutoEquipBlockState; //Field offset: 0xDD
	private bool _isAutoEquipAnimation; //Field offset: 0xDE
	private UniTask _task; //Field offset: 0xE0

	public bool IsAutoEquipAnimation
	{
		 get { } //Length: 184
	}

	public IReadOnlyList<Slot> Slots
	{
		 get { } //Length: 8
	}

	public ItemSlotsPanel() { }

	public void EndAnimationAutoEquip() { }

	public bool get_IsAutoEquipAnimation() { }

	public IReadOnlyList<Slot> get_Slots() { }

	public EquipmentSlot GetSlotByItem(ItemSlot itemSlot) { }

	public void OnAutoEquipTap() { }

	public void OnAutoEquipUndoTap() { }

	public virtual void OnCreate() { }

	private void ProgressSetsAnimation() { }

	public virtual void ResetElement() { }

	private void ResetSetsAnimation() { }

	public void SetSelectSlot(EquipmentSlot selectSlot) { }

	public void Setup(IDeckCard cardData, bool isArtifactsLocked, bool isEmptyTapped) { }

	public void StartAnimationAutoEquip(IReadOnlyList<IDataModelEquipment> autoEquipments) { }

	private void StartSetsAnimation() { }

	public void UnEquipAllTap() { }

	public void UpdateAutoEquip() { }

	public void UpdateSlots() { }

}

