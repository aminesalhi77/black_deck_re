using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardSkinShopDynamicView : PoolElement
{
	[CompilerGenerated]
	private Action m_OnFilterTapEvent;

	[SerializeField]
	private GameObject offerState;

	[SerializeField]
	private GameObject titleState;

	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	private GameObject titleFilterState;

	[SerializeField]
	private RectTransform offerRectTransform;

	[SerializeField]
	private RectTransform titleRectTransform;

	[SerializeField]
	private RectTransform emptyRectTransform;

	[SerializeField]
	private CardSkinOfferPanel cardSkinOfferPanel;

	[SerializeField]
	private FilterStateButton filterButton;

	[SerializeField]
	private TMP_Text titleText;

	private ILocalization _localization;

	public event Action OnFilterTapEvent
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

	public void Setup(IDataOfferActive? offer, bool isTitle, bool isTitleFilter, bool isTitleFilterBorder)
	{
	}

	public float GetHeight(IDataOfferActive? offer, bool isTitle)
	{
		return 0f;
	}

	public void OnFilterTap()
	{
	}

	public override void ResetElement()
	{
	}
}
