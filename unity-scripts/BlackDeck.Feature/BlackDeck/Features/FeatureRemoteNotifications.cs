namespace BlackDeck.Features;

public class FeatureRemoteNotifications : FeatureBase, IFeatureRemoteNotifications, IFeature
{
	private static readonly ILogger Logger;

	public int TimeZoneShiftMinutes => 0;

	private string PushToken => null;

	public bool IsDisable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public void UpdateRemoteProperties()
	{
	}

	private void OnTokenReceived(string token)
	{
	}

	private void TrySubscribeToNotifications()
	{
	}

	public void TellServerAboutNotificationSettings(bool disableNotifications)
	{
	}

	private void TrySetNotificationsLanguage()
	{
	}
}
