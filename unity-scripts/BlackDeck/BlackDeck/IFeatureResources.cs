using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureResources : IFeature
{
	event Action OnResourcesChanged;

	event Action OnResourceChanged;

	int GetResourceMaxValue(int rank, ConfigEnums.ResourceType resourceType);

	int GetResourceRegenTime(ConfigEnums.ResourceType resourceType);

	int GetResourceCount(ConfigEnums.ResourceType resourceType);

	int GetResourceCount(string currency);

	int GetResourceMaxValue(ConfigEnums.ResourceType resourceType);

	bool HasResource(ConfigEnums.ResourceType resourceType, int count);

	bool HasResource(string currency, int count);

	void UseResources(IReadOnlyCollection<IDataModelItem> items);

	string GetPriceString(string currency, int priceAmount);

	string GetPriceString(IReadOnlyDictionary<ConfigEnums.ResourceType, int> price);
}
