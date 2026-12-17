namespace BlackDeck.Data;

public class DataEventCheatDetected : IDataEventCheatDetected, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly AntiCheatState <AntiCheatState>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <CheatReason>k__BackingField; //Field offset: 0x18

	public override AntiCheatState AntiCheatState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override string CheatReason
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventCheatDetected(AntiCheatState antiCheatState, string cheatReason) { }

	[CompilerGenerated]
	public override AntiCheatState get_AntiCheatState() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_CheatReason() { }

}

