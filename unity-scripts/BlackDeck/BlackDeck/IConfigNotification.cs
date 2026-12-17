namespace BlackDeck;

public interface IConfigNotification
{
	ConfigEnums.NotificationType NotificationType { get; }

	string LocalizeKey { get; }

	int Param { get; }

	ConfigEnums.NotificationMorningAddiction MorningAddiction { get; }

	ConfigEnums.LockFeature LockFeature { get; }
}
