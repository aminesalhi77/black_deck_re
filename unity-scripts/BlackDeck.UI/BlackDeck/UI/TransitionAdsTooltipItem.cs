using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TransitionAdsTooltipItem : TransitionTooltipItem
{
	[SerializeField]
	private TimerButton timerButton;

	[SerializeField]
	private ScaleAnim scaleAnim;

	[SerializeField]
	private RotationAnim rotationAnim;

	[SerializeField]
	private Image adIcon;

	[SerializeField]
	private GameObject infoButton;

	[SerializeField]
	private TMP_Text adsButtonLabel;

	[Space]
	[SerializeField]
	private Sprite adIconSprite;

	[SerializeField]
	private Sprite adTicketSprite;

	private IDataModelAdRewardsPlaceCategory _placeCategory;

	private IConfigAdRewardsBattleRewardLoot _rewardConfig;

	private IFeatureTimer _featureTimer;

	private IFeatureAdRewards _featureAdRewards;

	public void SetupButton(IConfigAdRewardsBattleRewardLoot rewardConfig, bool isAvailable, bool isAdTicket)
	{
	}

	public void SetupButton(bool isAvailable, bool isAdTicket, bool isInfoAvailable, string adsLabel)
	{
	}

	public override void OnCreate()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void CalculateLeftTime()
	{
	}

	private void SetEnableAllAnimations(bool isEnable)
	{
	}

	public override void ResetElement()
	{
	}

	public void ShowInfo()
	{
	}
}
