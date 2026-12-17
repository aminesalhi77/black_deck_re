namespace BlackDeck.Features;

public class FeatureDungeonsDataProvider : IFeatureDungeonsDataProvider
{
	private readonly IData _data;

	private readonly IFeatureDungeonsConfigProvider _configProvider;

	public FeatureDungeonsDataProvider(IData data, IFeatureDungeonsConfigProvider configProvider)
	{
	}
}
