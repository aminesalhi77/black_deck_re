namespace BlackDeck.Notifications;

public sealed class NotificationBehavior : MonoBehaviour
{
	private bool _isPaused; //Field offset: 0x20

	public NotificationBehavior() { }

	private void OnApplicationFocus(bool hasFocus) { }

	private void OnApplicationPause(bool pauseStatus) { }

}

