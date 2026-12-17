namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureResources : FeatureBase, IFeatureResources, IFeature
{
	[CompilerGenerated]
	private Action OnResourcesChanged; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnResourceChanged; //Field offset: 0x18
	private IXPBoostFeature _featureXpBoost; //Field offset: 0x20
	private readonly StringBuilder _priceStringBuilder; //Field offset: 0x28
	private DataFeatureResources _dataFeatureResources; //Field offset: 0x30

	public override event Action OnResourceChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnResourcesChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public FeatureResources() { }

	[CompilerGenerated]
	public override void add_OnResourceChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnResourcesChanged(Action value) { }

	public override string GetPriceString(IReadOnlyDictionary<ResourceType, Int32> price) { }

	public override string GetPriceString(string currency, int priceAmount) { }

	public override int GetResourceCount(string currency) { }

	public override int GetResourceCount(ResourceType resourceType) { }

	public override int GetResourceMaxValue(ResourceType resourceType) { }

	public override int GetResourceMaxValue(int rank, ResourceType resourceType) { }

	public override int GetResourceRegenTime(ResourceType resourceType) { }

	public override bool HasResource(ResourceType resourceType, int count) { }

	public override bool HasResource(string currency, int count) { }

	private void InvokeOnResourceChanged() { }

	private void InvokeOnResourcesChanged() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnResourceChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnResourcesChanged(Action value) { }

	public override void UseResources(IReadOnlyCollection<IDataModelItem> items) { }

	private void UseResourcesHandler(IEventBase eventBase) { }

}

