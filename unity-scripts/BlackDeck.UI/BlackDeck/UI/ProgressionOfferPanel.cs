using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ProgressionOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private new Action m_OnCloseOffer;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private DownloadImage headerImage;

	[SerializeField]
	private List<Transform> offersPlacements;

	[SerializeField]
	private List<Transform> arrowsTransforms;

	[SerializeField]
	private TimerBarUI timerBar;

	private readonly List<ProgressionOfferItem> _items;

	private IEventTime _eventTime;

	private readonly List<Tween> _tweens;

	private IFeatureTimer _featureTimer;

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

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnClaim()
	{
	}

	private void SetupOffers()
	{
	}

	private void SetupNextOffer()
	{
	}

	private List<IDataOfferActive> GetOffersSequence()
	{
		return null;
	}

	private void UpdateTimer()
	{
	}

	private void OnOpenAnimation()
	{
	}

	private void OnClaimAnimation()
	{
	}

	private void SetItemsButtonsState(bool isEnabled)
	{
	}

	private void SetArrowsState(int itemsCount)
	{
	}
}
