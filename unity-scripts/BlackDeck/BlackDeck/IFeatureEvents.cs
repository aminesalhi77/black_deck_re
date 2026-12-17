namespace BlackDeck;

public interface IFeatureEvents : IFeature
{
	string CurrentEvent { get; }

	int CurrentEventBattle { get; set; }
}
