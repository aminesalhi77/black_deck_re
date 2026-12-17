namespace CodeStage.AntiCheat.Genuine.CodeHash;

[Nullable(0)]
[NullableContext(1)]
public class HashGeneratorResult
{
	[CompilerGenerated]
	private string <ErrorMessage>k__BackingField; //Field offset: 0x10
	private string summaryCodeHash; //Field offset: 0x18
	private BuildHashes buildHashes; //Field offset: 0x20

	[Obsolete("Please use SummaryHash property instead.")]
	public string CodeHash
	{
		 get { } //Length: 28
	}

	public private string ErrorMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FileHash[] FileHashes
	{
		 get { } //Length: 28
	}

	public bool Success
	{
		 get { } //Length: 16
	}

	public string SummaryHash
	{
		 get { } //Length: 28
	}

	public HashGeneratorResult() { }

	internal static HashGeneratorResult FromBuildHashes(BuildHashes buildHashes) { }

	internal static HashGeneratorResult FromError(string errorMessage) { }

	public string get_CodeHash() { }

	[CompilerGenerated]
	public string get_ErrorMessage() { }

	public FileHash[] get_FileHashes() { }

	public bool get_Success() { }

	public string get_SummaryHash() { }

	public bool HasFileHash(string hash) { }

	[CompilerGenerated]
	private void set_ErrorMessage(string value) { }

}

