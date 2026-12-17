using UnityEngine;

namespace BlackDeck.UI;

public class TrophyRoadLootPopUp : BaseWindowWithData<TrophyRoadLootPopUpData>
{
	[SerializeField]
	private GameItemLabel lootLabel;

	[SerializeField]
	private RectTransform panelParent;

	[SerializeField]
	[Space]
	[Header("Action panel")]
	private GameObject levelLockButtonState;

	[SerializeField]
	private TrophyRoadLevelItem levelItem;

	private ILocalization _localization;

	private IAssets _assets;

	private IUI _ui;

	private IModuleConfigCards _cards;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IFeatureRewards _featureRewards;

	private const string localizationKey = "PopUps.TrophyRoad";

	private PoolElement _contentPanel;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void OnLockClick()
	{
	}

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	protected override void OnOpen()
	{
	}

	private void SetupCard()
	{
	}

	private void SetupItem()
	{
	}

	private void SetupPackage()
	{
	}
}
