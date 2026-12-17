using System;
using System.Collections.Generic;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace BlackDeck;

public class MarketSlotElement : ScaleElement
{
	[Serializable]
	private struct MarketStates
	{
		public MarketState State;

		public GameObject Root;
	}

	private enum MarketState
	{
		Open = 0,
		Purchased = 1,
		CanUnlock = 2,
		Close = 3
	}

	private enum RewardType
	{
		Resource = 0,
		Card = 1,
		Equipment = 2
	}

	[Space]
	[SerializeField]
	private Transform lootRoot;

	[SerializeField]
	[Space]
	private List<MarketStates> states;

	[Space]
	[SerializeField]
	private TMP_Text buyButtonText;

	[SerializeField]
	private TMP_Text unlockButtonText;

	[SerializeField]
	[Space]
	private GameObject soloInfo;

	[SerializeField]
	private GameObject doubleInfo;

	[SerializeField]
	[Space]
	private TMP_Text slotName;

	[SerializeField]
	private TMP_Text doubleSlotName;

	[SerializeField]
	private RarityLabelPanel rarityLabelPanel;

	private LootItem _loot;

	private IFeatureMarket _featureMarket;

	private int _id;

	private MarketState _states;

	private UniTask _purchaseTask;

	public void Setup(int id, IFeatureMarket featureMarket)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateLoot()
	{
	}

	private void OnSlotPurchased(int id)
	{
	}

	private void CheckState()
	{
	}

	public void ResourceCountChanged()
	{
	}

	private void UpdateState()
	{
	}

	public void UnlockSlot()
	{
	}

	public void OnBuyButtonClick()
	{
	}

	public void RewardInfoClick()
	{
	}
}
