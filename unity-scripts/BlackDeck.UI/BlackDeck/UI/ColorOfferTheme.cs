using System.Collections.Generic;
using Coffee.UIEffects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ColorOfferTheme : BaseOfferTheme
{
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private GameObject descriptionPanel;

	[SerializeField]
	private RectTransform topSpace;

	[SerializeField]
	private GameObject colorState;

	[SerializeField]
	private GameObject gradientState;

	[SerializeField]
	private Image colorImage;

	[SerializeField]
	private UIGradient gradientImage;

	[SerializeField]
	private GameObject line1OneState;

	[SerializeField]
	private GameObject line1TwoState;

	[SerializeField]
	private GameObject line2State;

	[SerializeField]
	private GameObject line3State;

	[SerializeField]
	private ColorOfferBigItem line1OneItem;

	[SerializeField]
	private ColorOfferBigItem[] line1TwoItems;

	[SerializeField]
	private ColorLineReward line2Reward;

	[SerializeField]
	private ColorLineReward line3Reward;

	[SerializeField]
	private GameObject labelFlashOfferMask;

	[SerializeField]
	private GameObject bodyFlashOfferMask;

	[SerializeField]
	private float line1OfferHeight;

	[SerializeField]
	private float line2OfferHeight;

	[SerializeField]
	private float line3OfferHeight;

	[SerializeField]
	private float line2And3OfferHeight;

	[SerializeField]
	private float defaultTopSpaceHeight;

	[SerializeField]
	private float line2And3TopSpaceHeight;

	private bool _isLine2State;

	private bool _isLine3State;

	private bool _isLine1BigState;

	private bool _isLine2BigState;

	private IReadOnlyList<IDataModelItem> _rewards;

	public float Line1OfferHeight => 0f;

	public float Line2OfferHeight => 0f;

	public float Line3OfferHeight => 0f;

	public float Line2And3OfferHeight => 0f;

	protected override void SetupConfig()
	{
	}

	public override void SetRewards(IReadOnlyList<IDataModelItem> rewards)
	{
	}

	public void GetLineCounts(IOfferConfig config, IReadOnlyList<IDataModelItem> rewards, out int count1, out int count2, out int count3)
	{
		count1 = default;
		count2 = default;
		count3 = default;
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
