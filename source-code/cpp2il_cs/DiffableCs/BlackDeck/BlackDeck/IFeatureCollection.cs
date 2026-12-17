namespace BlackDeck;

public interface IFeatureCollection : IModuleInitialize, IModule, IModuleUpdate, IModuleLateUpdate, IModuleOnApplicationPause2, IModuleOnApplicationResume, IModuleDestroy
{

	[Nullable(1)]
	public IReadOnlyList<IFeature> FeaturesList
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public IReadOnlyList<IFeature> get_FeaturesList() { }

	[NullableContext(1)]
	public T GetFeature() { }

}

