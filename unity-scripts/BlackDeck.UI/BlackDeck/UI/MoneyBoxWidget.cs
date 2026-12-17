using System;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

[RequireComponent(typeof(CanvasGroup))]
public class MoneyBoxWidget : MonoBehaviour, IWidget
{
	[SerializeField]
	private bool displayWhenOfferActive;

	[SerializeField]
	private TMP_Text label;

	private RectTransform _rectTransform;

	private IEventTime _eventTime;

	private IFeatureOffers _featureOffers;

	private IFeatureMoneyBox _moneyBox;

	private IFeatureTimer _featureTimer;

	public Action OnHide;

	public Action OnShow;

	public RectTransform RectTransform => null;

	public bool Visible => false;

	public void Show()
	{
	}

	public void Hide()
	{
	}

	public void OnTap()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void UpdateTimer()
	{
	}

	private void OnOffersChangedHandler()
	{
	}
}
