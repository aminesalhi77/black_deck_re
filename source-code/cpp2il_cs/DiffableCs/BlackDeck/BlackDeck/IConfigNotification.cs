namespace BlackDeck;

[NullableContext(1)]
public interface IConfigNotification
{

	public string LocalizeKey
	{
		 get { } //Length: 0
	}

	public LockFeature LockFeature
	{
		 get { } //Length: 0
	}

	public NotificationMorningAddiction MorningAddiction
	{
		 get { } //Length: 0
	}

	public NotificationType NotificationType
	{
		 get { } //Length: 0
	}

	public int Param
	{
		 get { } //Length: 0
	}

	public string get_LocalizeKey() { }

	public LockFeature get_LockFeature() { }

	public NotificationMorningAddiction get_MorningAddiction() { }

	public NotificationType get_NotificationType() { }

	public int get_Param() { }

}

