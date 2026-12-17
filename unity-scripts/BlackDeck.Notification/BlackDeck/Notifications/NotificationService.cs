using System;

namespace BlackDeck.Notifications;

public abstract class NotificationService
{
	public static readonly ILogger Logger;

	public virtual void CancelAll()
	{
	}

	public virtual void Registration(string title, string body, string channel, DateTime time, ConfigEnums.NotificationType type)
	{
	}

	public virtual void RegisterChannels(string id, string name, object importance, string description)
	{
	}

	public virtual void CheckOpenNotification()
	{
	}

	protected string CreatePushNotificationJsonData(ConfigEnums.NotificationType type, DateTime time)
	{
		return null;
	}
}
