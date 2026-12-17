namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class DataSummonEventProgress : IDataSummonEventProgress
{
	[CompilerGenerated]
	private readonly string <ID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DateTime <EndTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x20

	public private override DateTime EndTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override string ID
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public DataSummonEventProgress(string id, DateTime endTime, bool isActive) { }

	[CompilerGenerated]
	public override DateTime get_EndTime() { }

	[CompilerGenerated]
	public override string get_ID() { }

	[CompilerGenerated]
	public override bool get_IsActive() { }

	[CompilerGenerated]
	private void set_EndTime(DateTime value) { }

	[CompilerGenerated]
	private void set_IsActive(bool value) { }

	public override void SetEndTime(DateTime value) { }

	public override void SetState(bool value) { }

}

