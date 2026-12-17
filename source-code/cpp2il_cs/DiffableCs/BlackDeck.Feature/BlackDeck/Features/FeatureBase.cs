namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public abstract class FeatureBase : IFeature
{

	protected IConfig config
	{
		 get { } //Length: 136
	}

	protected ILocalization localization
	{
		 get { } //Length: 88
	}

	protected IDataPlayer player
	{
		 get { } //Length: 248
	}

	protected FeatureBase() { }

	protected IConfig get_config() { }

	protected ILocalization get_localization() { }

	protected IDataPlayer get_player() { }

	public override T GetFeatureConfigProvider() { }

	public override void OnDispose() { }

	public override void OnInitialized() { }

}

