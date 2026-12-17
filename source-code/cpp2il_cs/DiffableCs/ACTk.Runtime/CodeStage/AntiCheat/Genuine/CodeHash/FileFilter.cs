namespace CodeStage.AntiCheat.Genuine.CodeHash;

[Nullable(0)]
[NullableContext(1)]
public class FileFilter
{
	public bool caseSensitive; //Field offset: 0x10
	public bool folderRecursive; //Field offset: 0x11
	public bool exactFileNameMatch; //Field offset: 0x12
	public bool exactFolderMatch; //Field offset: 0x13
	public string filterPath; //Field offset: 0x18
	public string filterExtension; //Field offset: 0x20
	public string filterFileName; //Field offset: 0x28

	public FileFilter() { }

	public override bool MatchesPath(string filePath, string root = null) { }

	public virtual string ToString() { }

}

