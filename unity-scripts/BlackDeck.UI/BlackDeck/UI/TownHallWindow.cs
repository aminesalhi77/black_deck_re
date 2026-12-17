using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TownHallWindow : BaseWindow, ITopPanelWindow
{
	private enum TownHallPanelType
	{
		None = 0,
		Factions = 1,
		CardClasses = 2,
		CardLevel = 3
	}

	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	[Space]
	private SwapStateButton factionsTabButton;

	[SerializeField]
	private SwapStateButton cardClassesTabButton;

	[SerializeField]
	private SwapStateButton cardLevelTabButton;

	[Space]
	[SerializeField]
	private GameObject factionsBackground;

	[SerializeField]
	private GameObject cardClassesBackground;

	[SerializeField]
	private GameObject cardLevelBackground;

	[SerializeField]
	[Space]
	private TownHallFactionsPanel factionsPanel;

	[SerializeField]
	private TownHallCardClassesPanel cardClassesPanel;

	[SerializeField]
	private TownHallCardLevelPanel cardLevelPanel;

	[SerializeField]
	[Space]
	private GameObject cardClassesLockTabTextState;

	[SerializeField]
	private GameObject cardClassesUnLockTabTextState;

	[SerializeField]
	private GameObject cardLevelLockTabTextState;

	[SerializeField]
	private GameObject cardLevelUnLockTabTextState;

	[Space]
	[SerializeField]
	private TMP_Text cardClassesLockTabText;

	[SerializeField]
	private TMP_Text cardLevelLockTabText;

	private TownHallPanelType _currentPanelType;

	private IFeatureCardLevelCap _featureCardLevelCap;

	private IFeatureTutorial _featureTutorial;

	private IFeatureRank _featureRank;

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

	public void OnInfoTap()
	{
	}

	public void OnFactionsTabTap()
	{
	}

	public void OnCardClassesTabTap()
	{
	}

	public void OnCardLevelTabTap()
	{
	}

	private void RefreshTabState()
	{
	}

	private void ResetPanels()
	{
	}
}
