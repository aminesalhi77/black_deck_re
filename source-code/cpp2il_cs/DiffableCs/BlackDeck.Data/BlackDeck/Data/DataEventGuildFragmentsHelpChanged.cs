namespace BlackDeck.Data;

public sealed class DataEventGuildFragmentsHelpChanged : IDataEventGuildFragmentsHelpChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly bool <IsTimeOutReset>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsResetCooldown>k__BackingField; //Field offset: 0x11

	public override bool IsResetCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsTimeOutReset
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventGuildFragmentsHelpChanged() { }

	public DataEventGuildFragmentsHelpChanged(bool isResetCooldown, bool isTimeOutReset) { }

	[CompilerGenerated]
	public override bool get_IsResetCooldown() { }

	[CompilerGenerated]
	public override bool get_IsTimeOutReset() { }

}

