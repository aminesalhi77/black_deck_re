using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SoftCurrencyConfig", menuName = "ScriptableObject/Configs/SoftCurrency")]
public class ConfigSoftCurrency : BaseConfig, IConfigSoftCurrency
{
	[SerializeField]
	private SoftCurrencyItem[] items;

	private Dictionary<string, SoftCurrencyItem>? _itemsMap;

	private Dictionary<string, SoftCurrencyItem> ItemsMap => null;

	public bool HasSoftCurrency(string softCurrency)
	{
		return false;
	}

	public bool IsHidden(string softCurrency)
	{
		return false;
	}

	public IEnumerable<PlaceOfReceipt> PlacesOfReceipt(string softCurrency)
	{
		return null;
	}

	public bool IsSoftCurrencyExpire(string softCurrency, DateTime currentTime, out ResourceExchange resourceExchange)
	{
		resourceExchange = default;
		return false;
	}

	public bool TryGetResourceExchange(string softCurrency, out ResourceExchange resourceExchange)
	{
		resourceExchange = default;
		return false;
	}
}
