using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LiveOpsRulesPanel : BaseElement
{
	[Header("Components")]
	[SerializeField]
	private LayoutElement rulesPanelLayoutElement;

	[Header("Settings")]
	[SerializeField]
	private float _rulePanelWidth;

	[SerializeField]
	private float singleTableCellSizeY;

	[Header("Color Settings")]
	[SerializeField]
	private Color backDarkColor;

	[SerializeField]
	private Color backGrayColor;

	[SerializeField]
	private Color backLightColor;

	[Space]
	[SerializeField]
	private Color titleBackDarkColor;

	[SerializeField]
	private Color titleBackGrayColor;

	[SerializeField]
	private Color titleBackLightColor;

	[SerializeField]
	[Header("Single Table Components")]
	private GameObject singleTablePanel;

	[SerializeField]
	private GridLayoutGroup singleTableGrid;

	[SerializeField]
	[Header("Separated Tables Components")]
	private GameObject doubleTablePanel;

	[SerializeField]
	private VerticalLayoutGroup doubleTableVerticalGroup;

	[SerializeField]
	[Header("Scroll Table Components")]
	[Space]
	private GameObject scrollTablePanel;

	[SerializeField]
	private VerticalLayoutGroup scrollTablePanelVerticalGroup;

	private readonly List<LiveOpsRuleTableGrid> _rulesTablesGrids;

	private readonly List<List<LiveOpsRuleItemUI>> _gridTableItems;

	private readonly List<LiveOpsRuleItemUI> _mergeRuleItems;

	private readonly List<LiveOpsRuleGrid> _gridTables;

	private int _gridTableIndex;

	private int _ruleTableGridIndex;

	private readonly List<LiveOpsRuleItemUI> _singleTableItems;

	private readonly List<LiveOpsRuleVerticalGrid> _scrollTableVerticalGrids;

	private readonly List<LiveOpsRuleGrid> _scrollTableGrids;

	private readonly List<List<LiveOpsRuleItemUI>> _scrollTableItems;

	private int _scrollTableIndex;

	private bool _isSingleTable;

	private bool _isSeparatedTables;

	private bool _isScrollTable;

	private string _eventPointsIconId;

	private readonly float _doubleTableCellSizeY;

	private readonly float _scrollTableHeaderCellSizeY;

	private readonly float _scrollTableCellSizeY;

	private readonly float _iconPreferredWidthCoefficient;

	private readonly string _eventPointKey;

	private const string LocalizeKey = "Windows.Event.";

	public override void ResetElement()
	{
	}

	public void Setup(IConfigLiveOpsEvent configLiveOpsEvent)
	{
	}

	private void SetupScrollTable(IConfigLiveOpsEvent configLiveOpsEvent, IReadOnlyList<IConfigMission> missions, IConfigRulesTableRow ruleTable)
	{
	}

	private void SetupSingleTable(IConfigLiveOpsEvent configLiveOpsEvent, IReadOnlyList<IConfigMission> missions, IConfigRulesTableRow ruleTable)
	{
	}

	private void SetupSeparatedTables(IConfigLiveOpsEvent configLiveOpsEvent, IReadOnlyList<IConfigMission> missions, IConfigRulesTableRow ruleTable)
	{
	}

	private void SetupRuleItems(IReadOnlyList<IConfigMission> missions, IConfigRulesTableRow ruleTable)
	{
	}

	private LiveOpsRuleItemUI GetRuleItem(string poolTag, Transform parent)
	{
		return null;
	}

	private void SetupRuleItemBackColor(int index, LiveOpsRuleItemUI ruleItem)
	{
	}
}
