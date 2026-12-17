namespace Facebook.Unity;

internal class ResultContainer
{
	private const string CanvasResponseKey = "response"; //Field offset: 0x0
	[CompilerGenerated]
	private string <RawResult>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IDictionary<String, Object> <ResultDictionary>k__BackingField; //Field offset: 0x18

	public private string RawResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public IDictionary<String, Object> ResultDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ResultContainer(IDictionary<String, Object> dictionary) { }

	public ResultContainer(string result) { }

	[CompilerGenerated]
	public string get_RawResult() { }

	[CompilerGenerated]
	public IDictionary<String, Object> get_ResultDictionary() { }

	private IDictionary<String, Object> GetWebFormattedResponseDictionary(IDictionary<String, Object> resultDictionary) { }

	[CompilerGenerated]
	private void set_RawResult(string value) { }

	[CompilerGenerated]
	public void set_ResultDictionary(IDictionary<String, Object> value) { }

}

