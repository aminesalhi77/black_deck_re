namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BlockTabButton : PoolElement
{
	[CompilerGenerated]
	private static Action<Int32> OnTabSelected; //Field offset: 0x0
	[SerializeField]
	private DownloadImage iconImage; //Field offset: 0x50
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x58
	[SerializeField]
	private TMP_Text daysText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x68
	[SerializeField]
	private StarsPanel starsPanel; //Field offset: 0x70
	[SerializeField]
	private GameObject checkState; //Field offset: 0x78
	[SerializeField]
	private GameObject activeState; //Field offset: 0x80
	[SerializeField]
	private SwapStateButton button; //Field offset: 0x88
	private IFeatureRewards _featureRewards; //Field offset: 0x90
	private int _index; //Field offset: 0x98
	private bool _isDisableState; //Field offset: 0x9C

	public static event Action<Int32> OnTabSelected
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public int Index
	{
		 get { } //Length: 8
	}

	public BlockTabButton() { }

	[CompilerGenerated]
	public static void add_OnTabSelected(Action<Int32> value) { }

	public int get_Index() { }

	public void OnTap() { }

	[CompilerGenerated]
	public static void remove_OnTabSelected(Action<Int32> value) { }

	public virtual void ResetElement() { }

	public void SetDisableState(bool isDisableState) { }

	public void SetSelectedState(bool isSelectedState) { }

	public void Setup(int index, IDataModelItem item) { }

}

