namespace BlackDeck;

public interface IDataEventGuildFragmentsHelpChanged : IDataEventBase, IEventBase
{

	public bool IsResetCooldown
	{
		 get { } //Length: 0
	}

	public bool IsTimeOutReset
	{
		 get { } //Length: 0
	}

	public bool get_IsResetCooldown() { }

	public bool get_IsTimeOutReset() { }

}

