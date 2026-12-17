namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SetItemSlot : PoolElement
{
	[CompilerGenerated]
	private static Action<SetItemSlot> OnItemTap; //Field offset: 0x0
	[SerializeField]
	private GameObject normalState; //Field offset: 0x50
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x58
	[SerializeField]
	private GameObject selectState; //Field offset: 0x60
	[SerializeField]
	private GameObject newState; //Field offset: 0x68
	[SerializeField]
	private GameObject checkState; //Field offset: 0x70
	[SerializeField]
	private DefaultButton button; //Field offset: 0x78
	[SerializeField]
	private ArtifactCard artifactCard; //Field offset: 0x80
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x88
	private IDataModelEquipment _dataEquipment; //Field offset: 0x90
	private bool _isNew; //Field offset: 0x98
	private bool _isSelectStateInit; //Field offset: 0x99
	private bool _isSoftFilterStateInit; //Field offset: 0x9A
	private bool _isSelectState; //Field offset: 0x9B
	private bool _isSoftFilterState; //Field offset: 0x9C
	private bool _isCheckStateInit; //Field offset: 0x9D
	private bool _isCheckState; //Field offset: 0x9E

	public static event Action<SetItemSlot> OnItemTap
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public IDataModelEquipment DataEquipment
	{
		 get { } //Length: 8
	}

	public bool IsCheckState
	{
		 get { } //Length: 8
	}

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public bool IsNew
	{
		 get { } //Length: 8
	}

	public bool IsSelectState
	{
		 get { } //Length: 8
	}

	public bool IsSoftFilterState
	{
		 get { } //Length: 8
	}

	public SetItemSlot() { }

	[CompilerGenerated]
	public static void add_OnItemTap(Action<SetItemSlot> value) { }

	public IDataModelEquipment get_DataEquipment() { }

	public bool get_IsCheckState() { }

	public bool get_IsEmpty() { }

	public bool get_IsNew() { }

	public bool get_IsSelectState() { }

	public bool get_IsSoftFilterState() { }

	private void OnRemovedNewBadgeChanged(IDataModelEquipment dataEquipment) { }

	public void OnTap() { }

	[CompilerGenerated]
	public static void remove_OnItemTap(Action<SetItemSlot> value) { }

	public virtual void ResetElement() { }

	public void SetCheckState(bool isCheckState) { }

	private void SetNewState(bool isNewState) { }

	public void SetSelectState(bool isSelectState) { }

	public void SetSoftFilterState(bool isSoftFilterState) { }

	public void Setup(IDataModelEquipment dataEquipment) { }

	public void UpdateInfo() { }

}

