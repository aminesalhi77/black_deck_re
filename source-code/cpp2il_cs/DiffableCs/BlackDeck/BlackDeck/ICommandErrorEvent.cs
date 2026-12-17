namespace BlackDeck;

public interface ICommandErrorEvent : IEventBase
{

	public bool IsMigrationNotSupport
	{
		 get { } //Length: 0
	}

	public bool get_IsMigrationNotSupport() { }

}

