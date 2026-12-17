using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class BasePriceConfig : ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("Sell Coin")]
	private int sellCoin;

	[SerializeField]
	[FromCsv("Buy Coin")]
	private int buyCoin;

	private ObscuredInt _obscuredSellCoin;

	private ObscuredInt _obscuredBuyCoin;

	public int SellCoin => 0;

	public int BuyCoin => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
