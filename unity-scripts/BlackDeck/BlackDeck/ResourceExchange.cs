using System;

namespace BlackDeck;

[Serializable]
public struct ResourceExchange
{
	public ConfigEnums.ResourceType resourceType;

	public int exchangeRate;
}
