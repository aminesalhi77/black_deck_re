using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class MainMenuWindow : BaseWindow, ITopPanelWindow
{
	public enum MainMenuTheme
	{
		Default = 0,
		Winter = 1
	}

	[Space]
	[SerializeField]
	[Header("Controller")]
	private TopPanel topPanel;

	[SerializeField]
	private ActivityRewardsButton activityRewardsBtn;

	[Space]
	[SerializeField]
	private MainMenuWindowAnim anim;

	[SerializeField]
	private MainMenuWindowButtons buttons;

	[SerializeField]
	private MainMenuOffersList offersList;

	[SerializeField]
	private MissionButtonPanel missionButtonPanel;

	[SerializeField]
	private TwoPageSwapScroll twoPageSwapScroll;

	[Space]
	[SerializeField]
	private RectTransform vignette;

	[SerializeField]
	private RectTransform windowRect;

	[Space]
	[SerializeField]
	[Header("Theme")]
	private List<Image> themeImages;

	[SerializeField]
	private GameObject snowParticle;

	[SerializeField]
	[HideInInspector]
	private MainMenuTheme activeTheme;

	private IFeatureMainMenu _featureMainMenu;

	private IFeatureApplication _featureApplication;

	private IFeatureTutorial _featureTutorial;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public MainMenuTheme ActiveTheme => MainMenuTheme.Default;

	public GameObject SnowParticle => null;

	public List<Image> ThemeImages => null;

	public ITopPanel TopPanel => null;

	public MainMenuWindowAnim Anim => null;

	public MainMenuWindowButtons Buttons => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterOpen()
	{
	}

	public override void OnVisible()
	{
	}

	public override void OnBack()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void OnPageChangedHandler(int page)
	{
	}

	public void SetAdventure()
	{
	}

	private void Update()
	{
	}

	private void OnOpenWindow(IBaseWindow baseWindow)
	{
	}

	private void OnAfterCloseWindow(IBaseWindow baseWindow)
	{
	}

	private void UpdateTwoPageSwapScrollActive()
	{
	}
}
