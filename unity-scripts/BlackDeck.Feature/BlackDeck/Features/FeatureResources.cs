using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BlackDeck.Data;

namespace BlackDeck.Features;

public class FeatureResources : FeatureBase, IFeatureResources, IFeature
{
	[CompilerGenerated]
	private Action m_OnResourcesChanged;

	[CompilerGenerated]
	private Action m_OnResourceChanged;

	private IXPBoostFeature _featureXpBoost;

	private readonly StringBuilder _priceStringBuilder;

	private DataFeatureResources _dataFeatureResources;

	public event Action OnResourcesChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnResourceChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private void InvokeOnResourcesChanged()
	{
	}

	private void InvokeOnResourceChanged()
	{
	}

	public int GetResourceMaxValue(int rank, ConfigEnums.ResourceType resourceType)
	{
		return 0;
	}

	public int GetResourceRegenTime(ConfigEnums.ResourceType resourceType)
	{
		return 0;
	}

	public int GetResourceCount(ConfigEnums.ResourceType resourceType)
	{
		return 0;
	}

	public int GetResourceCount(string currency)
	{
		return 0;
	}

	public int GetResourceMaxValue(ConfigEnums.ResourceType resourceType)
	{
		return 0;
	}

	public bool HasResource(ConfigEnums.ResourceType resourceType, int count)
	{
		return false;
	}

	public bool HasResource(string currency, int count)
	{
		return false;
	}

	public void UseResources(IReadOnlyCollection<IDataModelItem> items)
	{
	}

	public string GetPriceString(string currency, int priceAmount)
	{
		return null;
	}

	public string GetPriceString(IReadOnlyDictionary<ConfigEnums.ResourceType, int> price)
	{
		return null;
	}

	private void UseResourcesHandler(IEventBase eventBase)
	{
	}
}
