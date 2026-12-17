using System;
using System.Collections.Generic;
using BlackDeck.Analytics;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class UniversalShopWindow : BaseWindowWithData<UniversalShopWindowData>, ITopPanelWindow, IAnalyticsWindow
{
	[SerializeField]
	[Space]
	private TopPanel topPanel;

	[SerializeField]
	private RectTransform packsContainer;

	[SerializeField]
	[Space]
	private TMP_Text timerLabel;

	[SerializeField]
	private TMP_Text headerLabel;

	[SerializeField]
	private TMP_Text timerNameLabel;

	[SerializeField]
	[Space]
	private DownloadImage baner;

	[SerializeField]
	private DownloadImage background;

	[SerializeField]
	[Space]
	private RectTransform infoRect;

	[SerializeField]
	private GameObject timerPanel;

	[SerializeField]
	[Space]
	private GameObject findButtonState;

	[SerializeField]
	private DownloadImage findButtonIcon;

	private readonly List<IPoolElement> _dynamicElements;

	private IFeatureTimer _featureTimer;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureLiveOps _featureLiveOps;

	private IConfigShop _configShop;

	private DateTime _refreshTime;

	private const int MaxTopPanelElements = 2;

	public ITopPanel TopPanel => null;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public IReadOnlyDictionary<string, object> ScreenShowAnalytics => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnInfoButtonClick()
	{
	}

	public void OnFindButtonClick()
	{
	}

	private void SetupTopPanel()
	{
	}

	private void RefreshProducts()
	{
	}

	private void SetupProducts(IEnumerable<IConfigShopPack> packsConfig)
	{
	}

	private void SetupFindButton()
	{
	}

	private void SetupTimer()
	{
	}

	private void UpdateTimer()
	{
	}

	private IEnumerable<IConfigShopPack> GetShopPacks()
	{
		return null;
	}

	private void FeatureLiveOpsOnOnLiveOpsStatusChanged(string id)
	{
	}
}
