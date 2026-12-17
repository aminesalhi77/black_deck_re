namespace BlackDeck;

public interface IDataEventCheatDetected : IDataEventBase, IEventBase
{
	AntiCheatState AntiCheatState { get; }

	string CheatReason { get; }
}
