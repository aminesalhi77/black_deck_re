namespace BlackDeck;

public interface IDataEventCheatDetected : IDataEventBase, IEventBase
{

	public AntiCheatState AntiCheatState
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string CheatReason
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public AntiCheatState get_AntiCheatState() { }

	[NullableContext(1)]
	public string get_CheatReason() { }

}

