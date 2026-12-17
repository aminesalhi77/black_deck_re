namespace Facebook.Unity;

internal class GraphResult : ResultBase, IGraphResult, IResult
{
	[CompilerGenerated]
	private IList<Object> <ResultList>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Texture2D <Texture>k__BackingField; //Field offset: 0x58

	private IList<Object> ResultList
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override Texture2D Texture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal GraphResult(UnityWebRequestAsyncOperation result) { }

	[CompilerGenerated]
	public override Texture2D get_Texture() { }

	private void Init(string rawResult) { }

	[CompilerGenerated]
	private void set_ResultList(IList<Object> value) { }

	[CompilerGenerated]
	private void set_Texture(Texture2D value) { }

}

