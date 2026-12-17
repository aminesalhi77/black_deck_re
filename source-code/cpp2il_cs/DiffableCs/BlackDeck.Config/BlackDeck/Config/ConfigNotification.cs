namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigNotification : IConfigNotification
{
	[SerializeField]
	private NotificationType notificationType; //Field offset: 0x10
	[SerializeField]
	private string localizeKey; //Field offset: 0x18
	[SerializeField]
	private int param; //Field offset: 0x20
	[SerializeField]
	private NotificationMorningAddiction morningAddiction; //Field offset: 0x24
	[SerializeField]
	private LockFeature lockFeature; //Field offset: 0x28

	public override string LocalizeKey
	{
		 get { } //Length: 8
	}

	public override LockFeature LockFeature
	{
		 get { } //Length: 8
	}

	public override NotificationMorningAddiction MorningAddiction
	{
		 get { } //Length: 8
	}

	public override NotificationType NotificationType
	{
		 get { } //Length: 8
	}

	public override int Param
	{
		 get { } //Length: 8
	}

	public ConfigNotification() { }

	public override string get_LocalizeKey() { }

	public override LockFeature get_LockFeature() { }

	public override NotificationMorningAddiction get_MorningAddiction() { }

	public override NotificationType get_NotificationType() { }

	public override int get_Param() { }

}

