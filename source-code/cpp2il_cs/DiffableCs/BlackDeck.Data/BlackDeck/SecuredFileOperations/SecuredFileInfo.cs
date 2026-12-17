namespace BlackDeck.SecuredFileOperations;

[Nullable(0)]
[NullableContext(1)]
public struct SecuredFileInfo
{
	[CompilerGenerated]
	private string <Path>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <Filename>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private string <KeyKey>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <KeyHash>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <KeyDebugData>k__BackingField; //Field offset: 0x20

	public string BackupPath
	{
		 get { } //Length: 76
	}

	public private string Filename
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string KeyDebugData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string KeyHash
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string KeyKey
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string Path
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string TempPath
	{
		 get { } //Length: 76
	}

	public SecuredFileInfo(string filePath) { }

	public static void DeleteCryptoData(IEnumerable<String> files) { }

	public static void DeleteFiles(IEnumerable<String> files) { }

	public string get_BackupPath() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Filename() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_KeyDebugData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_KeyHash() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_KeyKey() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Path() { }

	public string get_TempPath() { }

	public string GetSavedHash() { }

	public string GetSavedKey() { }

	public void HashPresenceCheck() { }

	[CompilerGenerated]
	private void set_Filename(string value) { }

	[CompilerGenerated]
	private void set_KeyDebugData(string value) { }

	[CompilerGenerated]
	private void set_KeyHash(string value) { }

	[CompilerGenerated]
	private void set_KeyKey(string value) { }

	[CompilerGenerated]
	private void set_Path(string value) { }

}

