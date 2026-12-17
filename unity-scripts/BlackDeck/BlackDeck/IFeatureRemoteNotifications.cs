namespace BlackDeck;

public interface IFeatureRemoteNotifications : IFeature
{
	bool IsDisable { get; set; }

	void UpdateRemoteProperties();
}
