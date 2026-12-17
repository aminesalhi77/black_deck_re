using System.Collections.Generic;
using BlackDeck.Analytics;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace BlackDeck.UI;

public class SubscriptionSelectorPopUp : BaseWindowWithData<SubscriptionSelectorPopUpData>, IAnalyticsWindow
{
	[Space]
	[SerializeField]
	private HorizontalScrollSnap scrollSnap;

	[SerializeField]
	private RectTransform renewalAgreementButton;

	[SerializeField]
	private ShopSubscriptionSelector subscriptionSelector;

	[SerializeField]
	private ShopSubscribePanel[] pages;

	[SerializeField]
	private CanvasGroup subscriptionButtonContainer;

	[SerializeField]
	private GameObject activeButtonState;

	[SerializeField]
	private GameObject inactiveButtonState;

	[SerializeField]
	private TMP_Text descriptionLabel;

	[SerializeField]
	private string[] labelsLocalizationKeys;

	private int _currentPage;

	private IFeatureSubscribe _featureSubscribe;

	private bool _isButtonActiveState;

	private Sequence _buttonTween;

	private bool _isReady;

	private int _labelId;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public IReadOnlyDictionary<string, object> ScreenShowAnalytics => null;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SetPage(int page)
	{
	}

	private void Update()
	{
	}

	public void SubscriptionButtonClick()
	{
	}

	public void RestoreButtonClick()
	{
	}

	public void PolicyButtonClick()
	{
	}

	public void RenewalAgreementButtonClick()
	{
	}

	private void OnSelectionPageHandler(int index)
	{
	}

	private void SetSubscriptionButtonState(bool isAvailable, bool isActive)
	{
	}

	private void OnSelectionChangeStartHandler()
	{
	}

	private void OnSelectionChangeEndHandler(int index)
	{
	}

	private void UpdateSubscriptionButton()
	{
	}

	private void OnKillTween()
	{
	}
}
