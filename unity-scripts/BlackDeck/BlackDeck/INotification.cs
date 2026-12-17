namespace BlackDeck;

public interface INotification : IModule
{
	void DisableNotifications();

	void EnableNotifications();
}
