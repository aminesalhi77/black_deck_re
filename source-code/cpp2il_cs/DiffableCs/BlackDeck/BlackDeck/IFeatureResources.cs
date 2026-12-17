namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureResources : IFeature
{

	public event Action OnResourceChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnResourcesChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnResourceChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnResourcesChanged(Action value) { }

	public string GetPriceString(string currency, int priceAmount) { }

	public string GetPriceString(IReadOnlyDictionary<ResourceType, Int32> price) { }

	public int GetResourceCount(ResourceType resourceType) { }

	public int GetResourceCount(string currency) { }

	public int GetResourceMaxValue(int rank, ResourceType resourceType) { }

	public int GetResourceMaxValue(ResourceType resourceType) { }

	public int GetResourceRegenTime(ResourceType resourceType) { }

	public bool HasResource(ResourceType resourceType, int count) { }

	public bool HasResource(string currency, int count) { }

	[CompilerGenerated]
	public void remove_OnResourceChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnResourcesChanged(Action value) { }

	public void UseResources(IReadOnlyCollection<IDataModelItem> items) { }

}

