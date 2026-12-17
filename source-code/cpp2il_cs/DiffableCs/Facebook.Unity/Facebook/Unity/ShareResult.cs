namespace Facebook.Unity;

internal class ShareResult : ResultBase, IShareResult, IResult
{
	[CompilerGenerated]
	private string <PostId>k__BackingField; //Field offset: 0x50

	public private override string PostId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal static string PostIDKey
	{
		internal get { } //Length: 96
	}

	internal ShareResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public override string get_PostId() { }

	internal static string get_PostIDKey() { }

	[CompilerGenerated]
	private void set_PostId(string value) { }

	public virtual string ToString() { }

}

