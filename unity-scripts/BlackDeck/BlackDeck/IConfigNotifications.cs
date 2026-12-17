using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigNotifications
{
	IReadOnlyList<IConfigNotification> MorningNotifications { get; }

	IReadOnlyList<IConfigNotification> EveningNotifications { get; }

	IReadOnlyList<IConfigNotification> TimerNotifications { get; }

	IEnumerable<IConfigNotification> AllNotifications { get; }
}
