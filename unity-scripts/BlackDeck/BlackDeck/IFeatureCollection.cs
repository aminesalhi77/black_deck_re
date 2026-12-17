using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureCollection : IModuleInitialize, IModule, IModuleUpdate, IModuleLateUpdate, IModuleOnApplicationPause2, IModuleOnApplicationResume, IModuleDestroy
{
	IReadOnlyList<IFeature> FeaturesList { get; }

	T GetFeature<T>() where T : notnull, IFeature;
}
