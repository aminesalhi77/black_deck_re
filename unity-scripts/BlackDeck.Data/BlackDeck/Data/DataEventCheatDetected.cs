namespace BlackDeck.Data;

public class DataEventCheatDetected : IDataEventCheatDetected, IDataEventBase, IEventBase
{
	public AntiCheatState AntiCheatState { get; }

	public string CheatReason { get; }

	public DataEventCheatDetected(AntiCheatState antiCheatState, string cheatReason)
	{
	}
}
