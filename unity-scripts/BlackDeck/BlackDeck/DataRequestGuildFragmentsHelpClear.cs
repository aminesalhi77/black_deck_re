namespace BlackDeck;

public class DataRequestGuildFragmentsHelpClear : BaseRequest<DataRequestGuildFragmentsHelpClear, DataResultGuildFragmentsHelpClear>
{
	public bool IsTimeOutReset { get; }

	public bool IsResetCooldown { get; }

	public DataRequestGuildFragmentsHelpClear(bool isTimeOutReset = false, bool isResetCooldown = false)
	{
	}
}
