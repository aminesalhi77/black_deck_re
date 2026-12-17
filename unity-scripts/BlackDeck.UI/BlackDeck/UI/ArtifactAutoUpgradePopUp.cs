using UnityEngine;

namespace BlackDeck.UI;

public class ArtifactAutoUpgradePopUp : BaseWindowWithData<AutoUpgradePopupData>
{
	[SerializeField]
	private DefaultButton upgradeButton;

	[SerializeField]
	private AutoUpgradeButton[] buttons;

	private IFeatureTutorial _featureTutorial;

	private IFeatureSettings _featureSettings;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public void OnDestroy()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	protected override void OnOpen()
	{
	}

	private void UpdateButtonsState()
	{
	}

	private void SubscribeButtons()
	{
	}

	private void UnSubscribeButtons()
	{
	}

	private void ClickUpgradeHandler()
	{
	}

	private void SelectActiveButton()
	{
	}

	private void SelectLevelHandler(AutoUpgradeButton selectedButton)
	{
	}
}
