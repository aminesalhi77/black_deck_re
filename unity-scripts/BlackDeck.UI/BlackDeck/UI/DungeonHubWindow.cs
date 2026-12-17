using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class DungeonHubWindow : BaseWindow, ITopPanelWindow
{
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private RectTransform startComingNextPosition;

	[SerializeField]
	private RectTransform comingNextLabel;

	[SerializeField]
	private DungeonHubPanel dungeonAllPanel;

	private readonly List<DungeonHubPanel> _panels;

	private IAssets _assets;

	private IFeatureDungeons _featureDungeons;

	private IFeatureTimer _featureTimer;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureTutorial _featureTutorial;

	private List<IConfigDungeonChapter> _chaptersSorted;

	private int _startComingNextPosition;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void ShowInfoOnClick()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void UpdateDungeons(List<IConfigDungeonChapter> chaptersSorted)
	{
	}
}
