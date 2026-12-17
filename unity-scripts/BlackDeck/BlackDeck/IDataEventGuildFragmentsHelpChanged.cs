namespace BlackDeck;

public interface IDataEventGuildFragmentsHelpChanged : IDataEventBase, IEventBase
{
	bool IsTimeOutReset { get; }

	bool IsResetCooldown { get; }
}
