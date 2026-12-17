namespace BlackDeck.Features;

public class SentryOptionConfiguration : SentryOptionsConfiguration
{

	public SentryOptionConfiguration() { }

	[NullableContext(1)]
	public virtual void Configure(SentryUnityOptions options) { }

}

