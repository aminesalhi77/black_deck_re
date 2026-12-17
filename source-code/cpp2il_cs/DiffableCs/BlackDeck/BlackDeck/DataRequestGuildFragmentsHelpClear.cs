namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class DataRequestGuildFragmentsHelpClear : BaseRequest<DataRequestGuildFragmentsHelpClear, DataResultGuildFragmentsHelpClear>
{
	[CompilerGenerated]
	private readonly bool <IsTimeOutReset>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <IsResetCooldown>k__BackingField; //Field offset: 0x49

	public bool IsResetCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsTimeOutReset
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestGuildFragmentsHelpClear(bool isTimeOutReset = false, bool isResetCooldown = false) { }

	[CompilerGenerated]
	public bool get_IsResetCooldown() { }

	[CompilerGenerated]
	public bool get_IsTimeOutReset() { }

}

