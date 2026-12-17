namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsRulesPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigRulesTableRow, Boolean> <>9__37_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigRulesTableRow, Boolean> <>9__37_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IConfigRulesTableRow, Boolean> <>9__37_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IConfigRulesTableRow, Boolean> <>9__37_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Setup>b__37_0(IConfigRulesTableRow t) { }

		[NullableContext(0)]
		internal bool <Setup>b__37_1(IConfigRulesTableRow t) { }

		[NullableContext(0)]
		internal bool <Setup>b__37_2(IConfigRulesTableRow t) { }

		[NullableContext(0)]
		internal bool <Setup>b__37_3(IConfigRulesTableRow t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		[Nullable(0)]
		public IConfigRulesTableRow ruleTable; //Field offset: 0x10
		public int j; //Field offset: 0x18
		[Nullable(0)]
		public Func<IConfigMission, Boolean> <>9__0; //Field offset: 0x20

		public <>c__DisplayClass38_0() { }

		[NullableContext(0)]
		internal bool <SetupScrollTable>b__0(IConfigMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public IConfigRulesTableRow ruleTable; //Field offset: 0x10
		public int j; //Field offset: 0x18
		[Nullable(0)]
		public Func<IConfigMission, Boolean> <>9__0; //Field offset: 0x20

		public <>c__DisplayClass39_0() { }

		[NullableContext(0)]
		internal bool <SetupSingleTable>b__0(IConfigMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		[Nullable(0)]
		public IConfigRulesTableRow ruleTable; //Field offset: 0x10
		public int j; //Field offset: 0x18
		[Nullable(0)]
		public Func<IConfigMission, Boolean> <>9__0; //Field offset: 0x20

		public <>c__DisplayClass41_0() { }

		[NullableContext(0)]
		internal bool <SetupRuleItems>b__0(IConfigMission m) { }

	}

	private const string LocalizeKey = "Windows.Event."; //Field offset: 0x0
	[Header("Components")]
	[SerializeField]
	private LayoutElement rulesPanelLayoutElement; //Field offset: 0x30
	[Header("Settings")]
	[SerializeField]
	private float _rulePanelWidth; //Field offset: 0x38
	[SerializeField]
	private float singleTableCellSizeY; //Field offset: 0x3C
	[Header("Color Settings")]
	[SerializeField]
	private Color backDarkColor; //Field offset: 0x40
	[SerializeField]
	private Color backGrayColor; //Field offset: 0x50
	[SerializeField]
	private Color backLightColor; //Field offset: 0x60
	[SerializeField]
	[Space]
	private Color titleBackDarkColor; //Field offset: 0x70
	[SerializeField]
	private Color titleBackGrayColor; //Field offset: 0x80
	[SerializeField]
	private Color titleBackLightColor; //Field offset: 0x90
	[Header("Single Table Components")]
	[SerializeField]
	private GameObject singleTablePanel; //Field offset: 0xA0
	[SerializeField]
	private GridLayoutGroup singleTableGrid; //Field offset: 0xA8
	[Header("Separated Tables Components")]
	[SerializeField]
	private GameObject doubleTablePanel; //Field offset: 0xB0
	[SerializeField]
	private VerticalLayoutGroup doubleTableVerticalGroup; //Field offset: 0xB8
	[Header("Scroll Table Components")]
	[SerializeField]
	[Space]
	private GameObject scrollTablePanel; //Field offset: 0xC0
	[SerializeField]
	private VerticalLayoutGroup scrollTablePanelVerticalGroup; //Field offset: 0xC8
	private readonly List<LiveOpsRuleTableGrid> _rulesTablesGrids; //Field offset: 0xD0
	private readonly List<List`1<LiveOpsRuleItemUI>> _gridTableItems; //Field offset: 0xD8
	private readonly List<LiveOpsRuleItemUI> _mergeRuleItems; //Field offset: 0xE0
	private readonly List<LiveOpsRuleGrid> _gridTables; //Field offset: 0xE8
	private int _gridTableIndex; //Field offset: 0xF0
	private int _ruleTableGridIndex; //Field offset: 0xF4
	private readonly List<LiveOpsRuleItemUI> _singleTableItems; //Field offset: 0xF8
	private readonly List<LiveOpsRuleVerticalGrid> _scrollTableVerticalGrids; //Field offset: 0x100
	private readonly List<LiveOpsRuleGrid> _scrollTableGrids; //Field offset: 0x108
	private readonly List<List`1<LiveOpsRuleItemUI>> _scrollTableItems; //Field offset: 0x110
	private int _scrollTableIndex; //Field offset: 0x118
	private bool _isSingleTable; //Field offset: 0x11C
	private bool _isSeparatedTables; //Field offset: 0x11D
	private bool _isScrollTable; //Field offset: 0x11E
	private string _eventPointsIconId; //Field offset: 0x120
	private readonly float _doubleTableCellSizeY; //Field offset: 0x128
	private readonly float _scrollTableHeaderCellSizeY; //Field offset: 0x12C
	private readonly float _scrollTableCellSizeY; //Field offset: 0x130
	private readonly float _iconPreferredWidthCoefficient; //Field offset: 0x134
	private readonly string _eventPointKey; //Field offset: 0x138

	public LiveOpsRulesPanel() { }

	private LiveOpsRuleItemUI GetRuleItem(string poolTag, Transform parent) { }

	public virtual void ResetElement() { }

	public void Setup(IConfigLiveOpsEvent configLiveOpsEvent) { }

	private void SetupRuleItemBackColor(int index, LiveOpsRuleItemUI ruleItem) { }

	private void SetupRuleItems(IReadOnlyList<IConfigMission> missions, IConfigRulesTableRow ruleTable) { }

	private void SetupScrollTable(IConfigLiveOpsEvent configLiveOpsEvent, IReadOnlyList<IConfigMission> missions, IConfigRulesTableRow ruleTable) { }

	private void SetupSeparatedTables(IConfigLiveOpsEvent configLiveOpsEvent, IReadOnlyList<IConfigMission> missions, IConfigRulesTableRow ruleTable) { }

	private void SetupSingleTable(IConfigLiveOpsEvent configLiveOpsEvent, IReadOnlyList<IConfigMission> missions, IConfigRulesTableRow ruleTable) { }

}

