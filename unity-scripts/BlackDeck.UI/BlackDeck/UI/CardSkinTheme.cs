using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardSkinTheme : ImageOfferTheme
{
	[SerializeField]
	private OfferCardSkinState cardSkinState;

	[SerializeField]
	private ColorLineReward lineReward;

	[SerializeField]
	private Image colorImage;

	private IFeatureCardSkins _featureCardSkins;

	public override void OnCreate()
	{
	}

	protected override void SetupConfig()
	{
	}

	public override void SetRewards(IReadOnlyList<IDataModelItem> rewards)
	{
	}

	public override void ResetElement()
	{
	}
}
