using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class MainMenuOfferItem : PoolElement
{
	[SerializeField]
	private TextMeshProUGUI timerText;

	[SerializeField]
	private DownloadImage iconBack;

	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private GameObject godFragmentState;

	[Space]
	[SerializeField]
	private ScaleAnim[] scaleAnims;

	[SerializeField]
	private RotationAnim rotationAnim;

	private IFeatureOffers _featureOffers;

	private IFeatureTimer _featureTimer;

	private IEventTime _eventTime;

	private IDataOfferActive _offerProgress;

	private IOfferConfig _offerConfig;

	private string? _timerText;

	public override void OnCreate()
	{
	}

	public void Setup(IDataOfferActive offer)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetEnableAllAnimations(bool isEnable)
	{
	}

	public void OnClicked()
	{
	}

	private void UpdateUI()
	{
	}
}
