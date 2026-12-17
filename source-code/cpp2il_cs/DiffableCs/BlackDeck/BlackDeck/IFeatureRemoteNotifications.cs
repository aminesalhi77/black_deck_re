namespace BlackDeck;

public interface IFeatureRemoteNotifications : IFeature
{

	public bool IsDisable
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_IsDisable() { }

	public void set_IsDisable(bool value) { }

	public void UpdateRemoteProperties() { }

}

