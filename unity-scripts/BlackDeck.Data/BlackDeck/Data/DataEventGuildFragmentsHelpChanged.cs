namespace BlackDeck.Data;

public sealed class DataEventGuildFragmentsHelpChanged : IDataEventGuildFragmentsHelpChanged, IDataEventBase, IEventBase
{
	public bool IsTimeOutReset { get; }

	public bool IsResetCooldown { get; }

	public DataEventGuildFragmentsHelpChanged()
	{
	}

	public DataEventGuildFragmentsHelpChanged(bool isResetCooldown, bool isTimeOutReset)
	{
	}
}
