using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class DataPrice : IDataPrice, ISerializationCallbackReceiver
{
	[SerializeField]
	private string id;

	[SerializeField]
	private ConfigEnums.PurchasedCurrency currency;

	[SerializeField]
	private string price;

	[SerializeField]
	private ConfigEnums.PurchasedProduct product;

	[SerializeField]
	private string amount;

	[SerializeField]
	private string other;

	[SerializeField]
	[Space]
	private List<int> priceList;

	private ObscuredInt _obscuredCurrency;

	private ObscuredString _obscuredPrice;

	private ObscuredString _obscuredAmount;

	public string ID => null;

	public ConfigEnums.PurchasedCurrency Currency => ConfigEnums.PurchasedCurrency.Gem;

	public string Price => null;

	public ConfigEnums.PurchasedProduct Product => ConfigEnums.PurchasedProduct.Gem;

	public string Amount => null;

	public string Other => null;

	public IReadOnlyList<int> PriceList => null;

	public DataPrice(string id, ConfigEnums.PurchasedCurrency currency, string price, ConfigEnums.PurchasedProduct product, string amount, string other, List<int> priceList)
	{
	}

	public int GetPriceWithShift(IReadOnlyDictionary<string, int> shifts)
	{
		return 0;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
