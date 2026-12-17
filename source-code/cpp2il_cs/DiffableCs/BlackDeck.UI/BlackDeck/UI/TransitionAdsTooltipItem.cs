namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TransitionAdsTooltipItem : TransitionTooltipItem
{
	[SerializeField]
	private TimerButton timerButton; //Field offset: 0x78
	[SerializeField]
	private ScaleAnim scaleAnim; //Field offset: 0x80
	[SerializeField]
	private RotationAnim rotationAnim; //Field offset: 0x88
	[SerializeField]
	private Image adIcon; //Field offset: 0x90
	[SerializeField]
	private GameObject infoButton; //Field offset: 0x98
	[SerializeField]
	private TMP_Text adsButtonLabel; //Field offset: 0xA0
	[SerializeField]
	[Space]
	private Sprite adIconSprite; //Field offset: 0xA8
	[SerializeField]
	private Sprite adTicketSprite; //Field offset: 0xB0
	private IDataModelAdRewardsPlaceCategory _placeCategory; //Field offset: 0xB8
	private IConfigAdRewardsBattleRewardLoot _rewardConfig; //Field offset: 0xC0
	private IFeatureTimer _featureTimer; //Field offset: 0xC8
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0xD0

	public TransitionAdsTooltipItem() { }

	private void CalculateLeftTime() { }

	public virtual void OnCreate() { }

	private void OnTimerUpdated() { }

	public virtual void ResetElement() { }

	private void SetEnableAllAnimations(bool isEnable) { }

	public void SetupButton(IConfigAdRewardsBattleRewardLoot rewardConfig, bool isAvailable, bool isAdTicket) { }

	public void SetupButton(bool isAvailable, bool isAdTicket, bool isInfoAvailable, string adsLabel) { }

	public void ShowInfo() { }

}

