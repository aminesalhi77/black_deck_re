namespace BlackDeck.Features;

internal sealed class FeatureEvents : FeatureBase, IFeatureEvents, IFeature
{
	public string CurrentEvent { get; set; }

	public int CurrentEventBattle { get; set; }
}
