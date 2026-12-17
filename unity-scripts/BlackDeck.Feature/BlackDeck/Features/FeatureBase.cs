namespace BlackDeck.Features;

public abstract class FeatureBase : IFeature
{
	protected IConfig config => null;

	protected IDataPlayer player => null;

	protected ILocalization localization => null;

	public virtual void OnInitialized()
	{
	}

	public virtual void OnDispose()
	{
	}

	public virtual T GetFeatureConfigProvider<T>() where T : class
	{
		return null;
	}
}
