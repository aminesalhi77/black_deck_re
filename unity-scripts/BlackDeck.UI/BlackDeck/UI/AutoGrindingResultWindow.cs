using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class AutoGrindingResultWindow : BaseWindowWithData<AutoGrindingResultWindowData>
{
	[SerializeField]
	[Space]
	private TMP_Text battleCountText;

	[SerializeField]
	private TMP_Text staminaCountText;

	[SerializeField]
	private TMP_Text winsText;

	[SerializeField]
	private TMP_Text losesText;

	[SerializeField]
	private SubscribeButton subscribeButton;

	[SerializeField]
	private XPBoostMapButton xpBoostButton;

	[SerializeField]
	[Space]
	private RectTransform cardsRect;

	[SerializeField]
	private RectTransform lootRect;

	[Space]
	[SerializeField]
	private EffectScroll cardScrollView;

	[Space]
	[SerializeField]
	private EffectScroll lootScrollView;

	[SerializeField]
	private GameObject noLoot;

	[SerializeField]
	private string winsLosesFormat;

	[Space]
	[SerializeField]
	private GameObject[] disabledInstantBattlesOptions;

	private IFeatureAutoGrinding _featureAutoGrinding;

	private IFeatureMail _featureMail;

	private ConfigEnums.GameMode _gameModeType;

	private bool _isInstantBattles;

	private ConfigEnums.ResourceType _energyResourceType;

	private readonly List<UpgradeCardAfterBattleUI> _cards;

	private readonly List<PoolElement> _loots;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void OnOkButtonClick()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterOpen()
	{
	}

	private void SetupUpgradeCards()
	{
	}

	private void SetupLoot()
	{
	}

	private void ClearCards()
	{
	}

	private void ClearLoot()
	{
	}

	protected override void ResetWindow()
	{
	}
}
