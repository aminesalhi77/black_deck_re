namespace CodeStage.AntiCheat.Genuine.CodeHash;

[Nullable(0)]
[NullableContext(1)]
public class BuildHashes
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<FileHash> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__9_0(FileHash x, FileHash y) { }

	}

	[CompilerGenerated]
	private readonly string <BuildPath>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly FileHash[] <FileHashes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <SummaryHash>k__BackingField; //Field offset: 0x20

	public string BuildPath
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FileHash[] FileHashes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string SummaryHash
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal BuildHashes(string buildPath, List<FileHash> fileHashes, SHA1Wrapper sha1) { }

	internal BuildHashes(string buildPath, FileHash[] fileHashes, string summaryHash) { }

	private string CalculateSummaryCodeHash(List<FileHash> fileHashes, SHA1Wrapper sha1) { }

	[CompilerGenerated]
	public string get_BuildPath() { }

	[CompilerGenerated]
	public FileHash[] get_FileHashes() { }

	[CompilerGenerated]
	public string get_SummaryHash() { }

	public bool HasFileHash(string hash) { }

	public void PrintToConsole() { }

}

