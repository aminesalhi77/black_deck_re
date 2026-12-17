namespace Facebook.Unity;

internal class AppRequestResult : ResultBase, IAppRequestResult, IResult
{
	[CompilerGenerated]
	private string <RequestID>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private IEnumerable<String> <To>k__BackingField; //Field offset: 0x58

	public private override string RequestID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override IEnumerable<String> To
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public AppRequestResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public override string get_RequestID() { }

	[CompilerGenerated]
	public override IEnumerable<String> get_To() { }

	[CompilerGenerated]
	private void set_RequestID(string value) { }

	[CompilerGenerated]
	private void set_To(IEnumerable<String> value) { }

	public virtual string ToString() { }

}

