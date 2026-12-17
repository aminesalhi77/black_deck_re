using System;
using System.Runtime.CompilerServices;
using Coffee.UIEffects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class NoAdsOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private new Action m_OnCloseOffer;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	[Space]
	private TMP_Text priceText;

	[SerializeField]
	private GameObject saleState;

	[SerializeField]
	private TMP_Text oldPriceText;

	[SerializeField]
	private TMP_Text saleText;

	[SerializeField]
	private GameObject buyState;

	[SerializeField]
	private GameObject purchasedState;

	[SerializeField]
	private GameObject disableState;

	[SerializeField]
	[Space]
	private ColorLineReward colorLineReward;

	[SerializeField]
	[Space]
	private GameObject colorState;

	[SerializeField]
	private GameObject gradientState;

	[SerializeField]
	private Image colorImage;

	[SerializeField]
	private UIGradient gradientImage;

	private IFeatureIAP _featureIAP;

	private IFeatureRewards _featureRewards;

	private const string LoadingKey = "Windows.Offers.Loading";

	public new event Action OnCloseOffer
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupColor()
	{
	}

	public void OnBuyTap()
	{
	}

	private void SetBuyState()
	{
	}

	private void SetPurchasedState()
	{
	}
}
