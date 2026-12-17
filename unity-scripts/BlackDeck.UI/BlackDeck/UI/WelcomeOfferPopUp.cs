using System.Collections.Generic;
using BlackDeck.Analytics;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class WelcomeOfferPopUp : BaseWindowWithData<OfferPopUpWindowData>, IAnalyticsWindow
{
	[SerializeField]
	private DownloadImage backImage;

	[SerializeField]
	private TimerBarUI nextRewardTimerBar;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private RectTransform line1;

	[SerializeField]
	private RectTransform line2;

	[SerializeField]
	private GameObject nextRewardTimerState;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private TMP_Text descriptionText;

	private IFeatureOffers _featureOffers;

	private IFeatureTimer _featureTimer;

	private IDataOfferActive _progress;

	private DataTypes.SourceType _source;

	private IOfferConfig _config;

	private IOfferConfig _buyOfferConfig;

	private IReadOnlyList<IDataOfferActive> _progressOtherOffers;

	private readonly List<WelcomeOfferItem> _items;

	private IEventTime _eventTime;

	private bool _isTimerState;

	private int _activeIndex;

	private IDataOfferActive _activeOffer;

	private UniTask _buyOffer;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	IReadOnlyDictionary<string, object> IAnalyticsWindow.ScreenShowAnalytics => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnBack()
	{
	}

	public void OnCloseTap()
	{
	}

	private void SetupConfig()
	{
	}

	private void AddItems(int startIndex, int endIndex, RectTransform root)
	{
	}

	private void UpdateTimer()
	{
	}

	private void OnOfferClaim(WelcomeOfferItem item)
	{
	}

	private void OnBuyCallBack(string offerId, IReadOnlyList<IDataModelItem> rewards)
	{
	}

	private void ShowReward(string offerId, IReadOnlyList<IDataModelItem> rewards)
	{
	}
}
