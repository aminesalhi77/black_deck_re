namespace CodeStage.AntiCheat.Genuine.CodeHash;

[Nullable(0)]
[NullableContext(1)]
public class FileHash
{
	[CompilerGenerated]
	private readonly string <Path>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Hash>k__BackingField; //Field offset: 0x18

	public string Hash
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Path
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal FileHash(string path, string hash) { }

	[CompilerGenerated]
	public string get_Hash() { }

	[CompilerGenerated]
	public string get_Path() { }

}

