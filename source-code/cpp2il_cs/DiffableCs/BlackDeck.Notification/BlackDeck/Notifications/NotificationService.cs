namespace BlackDeck.Notifications;

[Nullable(0)]
[NullableContext(1)]
public abstract class NotificationService
{
	public static readonly ILogger Logger; //Field offset: 0x0

	private static NotificationService() { }

	protected NotificationService() { }

	public override void CancelAll() { }

	public override void CheckOpenNotification() { }

	protected string CreatePushNotificationJsonData(NotificationType type, DateTime time) { }

	public override void RegisterChannels(string id, string name, object importance, string description) { }

	public override void Registration(string title, string body, string channel, DateTime time, NotificationType type) { }

}

