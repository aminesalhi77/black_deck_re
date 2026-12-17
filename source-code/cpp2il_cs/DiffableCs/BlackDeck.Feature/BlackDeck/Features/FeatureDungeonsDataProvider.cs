namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureDungeonsDataProvider : IFeatureDungeonsDataProvider
{
	private readonly IData _data; //Field offset: 0x10
	private readonly IFeatureDungeonsConfigProvider _configProvider; //Field offset: 0x18

	public FeatureDungeonsDataProvider(IData data, IFeatureDungeonsConfigProvider configProvider) { }

}

