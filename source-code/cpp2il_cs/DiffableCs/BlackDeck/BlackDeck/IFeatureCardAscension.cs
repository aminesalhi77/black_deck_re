namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardAscension : IFeature
{

	public event Action<IDataEventCardAscension> OnCardAscension
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<ResourceType, Int32> OnMixSouls
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardAscension(Action<IDataEventCardAscension> value) { }

	[CompilerGenerated]
	public void add_OnMixSouls(Action<ResourceType, Int32> value) { }

	public UniTask CardAscension(IDeckCard targetCard) { }

	public bool CheckAscensionPrice(IDeckCard card) { }

	public bool CheckSoulMixResources(ResourceType targetSoul, int amount) { }

	public IReadOnlyList<IResourceItem> GetAllAscensionResourceTypes() { }

	public IReadOnlyList<IResourcePrice> GetAscensionPrice(IDeckCard card) { }

	public int GetSoulMixPrice(ResourceType targetSoul, int amount) { }

	public UniTask MixSouls(ResourceType targetSoul, int amount) { }

	[CompilerGenerated]
	public void remove_OnCardAscension(Action<IDataEventCardAscension> value) { }

	[CompilerGenerated]
	public void remove_OnMixSouls(Action<ResourceType, Int32> value) { }

	public bool TryGetSoulNextTier(ResourceType soul, out ResourceType outValue) { }

	public bool TryGetSoulPrevTier(ResourceType soul, out ResourceType outValue) { }

}

