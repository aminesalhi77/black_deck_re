namespace BlackDeck;

[NullableContext(1)]
public interface IConfigNotifications
{

	public IEnumerable<IConfigNotification> AllNotifications
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigNotification> EveningNotifications
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigNotification> MorningNotifications
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigNotification> TimerNotifications
	{
		 get { } //Length: 0
	}

	public IEnumerable<IConfigNotification> get_AllNotifications() { }

	public IReadOnlyList<IConfigNotification> get_EveningNotifications() { }

	public IReadOnlyList<IConfigNotification> get_MorningNotifications() { }

	public IReadOnlyList<IConfigNotification> get_TimerNotifications() { }

}

