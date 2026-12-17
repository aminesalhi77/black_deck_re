using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class FuseCardBaseUI : SummonCardBaseUI
{
	[Space]
	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[Space]
	[SerializeField]
	private StarsPanel stars;

	[SerializeField]
	[Space]
	private CanvasGroup cardLightGold;

	[SerializeField]
	[Space]
	private GameObject timerBar;

	[SerializeField]
	private TextMeshProUGUI timerText;

	private IConfigFuseCard _fuseConfig;

	private IConfigCard _cardConfig;

	private int _id;

	private SummonSnapScroll _scroll;

	private CardStarController _cardStarController;

	private bool _state;

	private bool _isTimeLimited;

	private IFeatureTimer _featureTimer;

	private IFeatureFuse _featureFuse;

	public IConfigCard Config => null;

	protected override bool RarityFrameVisible()
	{
		return false;
	}

	public override void Setup(ISummonItem summonItem, int id = -1, SummonSnapScroll scroll = null, bool isFoil = false, bool isLevelCapped = true, bool showUpgrade = false, bool showName = true, bool simpleIcon = false, bool isRarityLabel = false)
	{
	}

	private void Setup(IConfigCard cardConfig, int id = -1, SummonSnapScroll scroll = null)
	{
	}

	public override void ResetElement()
	{
	}

	public override void SetActive(bool fast = false)
	{
	}

	public override void SetInactive(bool fast = false)
	{
	}

	public void OnCardClick()
	{
	}

	private void TimerUpdatedHandler()
	{
	}
}
