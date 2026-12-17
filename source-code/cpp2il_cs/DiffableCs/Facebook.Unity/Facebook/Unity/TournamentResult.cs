namespace Facebook.Unity;

internal class TournamentResult : ResultBase, ITournamentResult, IResult, IDialogResult
{
	[CompilerGenerated]
	private string <TournamentId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <ContextId>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private int <EndTime>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <TournamentTitle>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private IDictionary<String, String> <Payload>k__BackingField; //Field offset: 0x70

	public private string ContextId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int EndTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private IDictionary<String, String> Payload
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string TournamentId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string TournamentTitle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal TournamentResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public string get_ContextId() { }

	[CompilerGenerated]
	public int get_EndTime() { }

	[CompilerGenerated]
	public IDictionary<String, String> get_Payload() { }

	[CompilerGenerated]
	public string get_TournamentId() { }

	[CompilerGenerated]
	public string get_TournamentTitle() { }

	[CompilerGenerated]
	private void set_ContextId(string value) { }

	[CompilerGenerated]
	private void set_EndTime(int value) { }

	[CompilerGenerated]
	private void set_Payload(IDictionary<String, String> value) { }

	[CompilerGenerated]
	private void set_TournamentId(string value) { }

	[CompilerGenerated]
	private void set_TournamentTitle(string value) { }

	public virtual string ToString() { }

}

