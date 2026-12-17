namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseMenuPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public List<RaycastResult> raycastResults; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <IsPressedSelf>b__0(GameObject t) { }

	}

	[SerializeField]
	private RectTransform menuContainer; //Field offset: 0x30
	[SerializeField]
	[Space]
	private GameObject menuExpandButton; //Field offset: 0x38
	[SerializeField]
	private GameObject menuCollapseButton; //Field offset: 0x40
	[SerializeField]
	private GameObject mainMenuRoll; //Field offset: 0x48
	[SerializeField]
	private BaseWindow window; //Field offset: 0x50
	[SerializeField]
	private int menuRollLimit; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsExpandMenu>k__BackingField; //Field offset: 0x5C

	public RectTransform Container
	{
		 get { } //Length: 8
	}

	public private bool IsExpandMenu
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	protected BaseMenuPanel() { }

	protected override void CheckCollapseMenu() { }

	public void CollapseMenu() { }

	public void ExpandMenu() { }

	public RectTransform get_Container() { }

	[CompilerGenerated]
	public bool get_IsExpandMenu() { }

	protected override bool IsNeedShow(GameObject go) { }

	private bool IsPressedSelf(GameObject[] targets) { }

	[CompilerGenerated]
	private void set_IsExpandMenu(bool value) { }

	private void Update() { }

	public void UpdateState() { }

	private int VisibleChildCount() { }

}

