namespace SRDebugger.UI.Tabs;

[Nullable(0)]
[NullableContext(1)]
public class OptionsTabController : SRMonoBehaviourEx
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<OptionDefinition> <>9__30_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <CreateCategory>b__30_0(OptionDefinition d1, OptionDefinition d2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		[Nullable(0)]
		public OptionsTabController <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public CategoryInstance categoryInstance; //Field offset: 0x18

		public <>c__DisplayClass30_0() { }

		internal void <CreateCategory>b__1(bool b) { }

	}

	[Nullable(0)]
	private class CategoryInstance
	{
		[CompilerGenerated]
		private CategoryGroup <CategoryGroup>k__BackingField; //Field offset: 0x10
		public readonly List<OptionsControlBase> Options; //Field offset: 0x18

		public private CategoryGroup CategoryGroup
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public CategoryInstance(CategoryGroup group) { }

		[CompilerGenerated]
		public CategoryGroup get_CategoryGroup() { }

		[CompilerGenerated]
		private void set_CategoryGroup(CategoryGroup value) { }

	}

	private readonly List<OptionsControlBase> _controls; //Field offset: 0x30
	private readonly List<CategoryInstance> _categories; //Field offset: 0x38
	private readonly Dictionary<OptionDefinition, OptionsControlBase> _options; //Field offset: 0x40
	private bool _queueRefresh; //Field offset: 0x48
	private bool _selectionModeEnabled; //Field offset: 0x49
	private Canvas _optionCanvas; //Field offset: 0x50
	[RequiredField]
	public ActionControl ActionControlPrefab; //Field offset: 0x58
	[RequiredField]
	public CategoryGroup CategoryGroupPrefab; //Field offset: 0x60
	[RequiredField]
	public RectTransform ContentContainer; //Field offset: 0x68
	[RequiredField]
	public GameObject NoOptionsNotice; //Field offset: 0x70
	[RequiredField]
	public Toggle PinButton; //Field offset: 0x78
	[RequiredField]
	public GameObject PinPromptSpacer; //Field offset: 0x80
	[RequiredField]
	public GameObject PinPromptText; //Field offset: 0x88
	private bool _isTogglingCategory; //Field offset: 0x90

	public OptionsTabController() { }

	private void Clear() { }

	private void CommitPinnedOptions() { }

	protected void CreateCategory(string title, List<OptionDefinition> options) { }

	private void OnCategorySelectionToggle(CategoryInstance category, bool selected) { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnOptionPinnedStateChanged(OptionDefinition optionDefinition, bool isPinned) { }

	private void OnOptionSelectionToggle(bool selected) { }

	private void OnOptionsUpdated(object sender, EventArgs eventArgs) { }

	private void PanelOnVisibilityChanged(IDebugPanelService debugPanelService, bool b) { }

	protected void Populate() { }

	private void Refresh() { }

	private void RefreshCategorySelection() { }

	public void SetSelectionModeEnabled(bool isEnabled) { }

	protected virtual void Start() { }

	protected virtual void Update() { }

}

