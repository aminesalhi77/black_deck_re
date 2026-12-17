using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ImageOfferTheme : BaseOfferTheme
{
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private Image headerBackImage;

	[SerializeField]
	private DownloadImage backImage;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private Transform rewardsRoot;

	[SerializeField]
	private GridLayoutGroup rewardGrid;

	[SerializeField]
	private Transform rewardTransform;

	[SerializeField]
	private GameObject labelFlashOfferFrameMask;

	[SerializeField]
	private GameObject bodyFlashOfferFrameMask;

	[SerializeField]
	[Space]
	private float offerHeight;

	[SerializeField]
	private float rewardScaleOne;

	[SerializeField]
	private float rewardScaleTwo;

	[SerializeField]
	private float rewardScaleThree;

	[SerializeField]
	private float rewardScaleOther;

	[SerializeField]
	[Space]
	private Sprite[] headerSprites;

	private readonly List<OfferItem> _rewards;

	public IReadOnlyList<OfferItem> Rewards => null;

	protected override void SetupConfig()
	{
	}

	public override void SetRewards(IReadOnlyList<IDataModelItem> rewards)
	{
	}

	public override void EnableFlashOfferComponents(bool isEnable)
	{
	}

	public override float GetOfferHeight(string description)
	{
		return 0f;
	}

	public override void ResetElement()
	{
	}
}
