using System;

namespace BlackDeck.Notifications;

public class AndroidService : NotificationService
{
	public override void CancelAll()
	{
	}

	public override void Registration(string title, string body, string channel, DateTime time, ConfigEnums.NotificationType type)
	{
	}

	public override void RegisterChannels(string id, string name, object importance, string description)
	{
	}

	public override void CheckOpenNotification()
	{
	}
}
