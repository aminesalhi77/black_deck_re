namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SellPanel : BaseElement
{
	[CompilerGenerated]
	private static Action<SellPanel> OnCancel; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<SellPanel> OnSell; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<SellPanel> OnSelectAll; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<SellPanel> OnDeselectAll; //Field offset: 0x18
	[SerializeField]
	private DefaultButton selectAllButton; //Field offset: 0x30
	[SerializeField]
	private DefaultButton deselectAllButton; //Field offset: 0x38
	[SerializeField]
	private CanvasGroup selectAllCanvasGroup; //Field offset: 0x40
	[SerializeField]
	private CanvasGroup deselectAllCanvasGroup; //Field offset: 0x48
	[SerializeField]
	[Space]
	private SwapStateButton sellButton; //Field offset: 0x50
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text coinsText; //Field offset: 0x60
	[SerializeField]
	private string coinsFormatString; //Field offset: 0x68
	private float _allButtonAlpha; //Field offset: 0x70
	private int _filtredCount; //Field offset: 0x74
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x78
	private List<IDataModelEquipment> _items; //Field offset: 0x80

	public static event Action<SellPanel> OnCancel
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public static event Action<SellPanel> OnDeselectAll
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public static event Action<SellPanel> OnSelectAll
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public static event Action<SellPanel> OnSell
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public List<IDataModelEquipment> Items
	{
		 get { } //Length: 8
	}

	public SellPanel() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private int <UpdateItems>b__38_0(IDataModelEquipment e) { }

	[CompilerGenerated]
	public static void add_OnCancel(Action<SellPanel> value) { }

	[CompilerGenerated]
	public static void add_OnDeselectAll(Action<SellPanel> value) { }

	[CompilerGenerated]
	public static void add_OnSelectAll(Action<SellPanel> value) { }

	[CompilerGenerated]
	public static void add_OnSell(Action<SellPanel> value) { }

	private void ChangeAllButtonState(CanvasGroup canvasGroup, DefaultButton button, bool isEnable) { }

	private void CheckAllButtons() { }

	public void DeselectAllItems() { }

	public void DeselectAllTap() { }

	public List<IDataModelEquipment> get_Items() { }

	public void OnCancelTap() { }

	public void OnSellTap() { }

	[CompilerGenerated]
	public static void remove_OnCancel(Action<SellPanel> value) { }

	[CompilerGenerated]
	public static void remove_OnDeselectAll(Action<SellPanel> value) { }

	[CompilerGenerated]
	public static void remove_OnSelectAll(Action<SellPanel> value) { }

	[CompilerGenerated]
	public static void remove_OnSell(Action<SellPanel> value) { }

	public virtual void ResetElement() { }

	public void SelectAllItems(List<IDataModelEquipment> items) { }

	public void SelectAllTap() { }

	public void SetCheckItem(IDataModelEquipment item, bool isCheck) { }

	public void Setup(SellPanel otherSellPanel = null) { }

	public void UpdateFiltredCount(int count) { }

	private void UpdateItems() { }

}

