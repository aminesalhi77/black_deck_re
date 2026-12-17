namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class FileCache
{
	[Nullable(0)]
	internal struct Settings
	{
		public string AesKeyPrefsPrefix; //Field offset: 0x0
		public string AesIvPrefsPrefix; //Field offset: 0x8
		public string MainDirectory; //Field offset: 0x10

	}

	private readonly Settings _settings; //Field offset: 0x10

	public FileCache(Settings settings) { }

	public void Clear(IEnumerable<String> excludeHashes) { }

	private string GetFilePath(string fileName, string hash) { }

	private string GetFilePrefsKey(string fileName, string hash) { }

	public bool HasFile(string fileName, string hash) { }

	private Aes LoadAes(string prefsKey) { }

	public Stream OpenCryptoRead(string fileName, string hash) { }

	public Stream OpenCryptoWrite(string fileName, string hash) { }

	public Stream OpenRead(string fileName, string hash) { }

	public Stream OpenWrite(string fileName, string hash) { }

	private void SaveAes(string prefsKey, Aes aes) { }

}

