using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class CardSkinsShopContent : BaseElement
{
	[SerializeField]
	private CardSkinShopDynamicGrid cardSkinShopDynamicGrid;

	[SerializeField]
	private RectTransform shopPacksRoot;

	private IUI _ui;

	private IFeatureOffers _featureOffers;

	private IFeatureCardSkins _featureCardSkins;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureTimer _featureTimer;

	private CardSkinShopDynamicView? _cardSkinDynamicView;

	private readonly List<CardSkinShopDynamicController> _cardSkinControllers;

	private CardSkinsFilterWindowData _cardSkinsFilterWindowData;

	private readonly List<IPoolElement> _dynamicElements;

	private IConfigShop _configShop;

	private DateTime _refreshTime;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateOffers()
	{
	}

	private void OnFilterTap()
	{
	}

	private void OnFilterApply(int type, int faction, int tribe, int rarity)
	{
	}

	private bool CheckFilter(IDataOfferActive offer)
	{
		return false;
	}

	private void RefreshProducts()
	{
	}

	private void SetupProducts(IEnumerable<IConfigShopPack> packsConfig)
	{
	}

	private IEnumerable<IConfigShopPack> GetShopPacks()
	{
		return null;
	}

	private void SetupTimer()
	{
	}

	private void UpdateTimer()
	{
	}
}
