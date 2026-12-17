using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

namespace BlackDeck;

public class FileCache
{
	public struct Settings
	{
		public string AesKeyPrefsPrefix;

		public string AesIvPrefsPrefix;

		public string MainDirectory;
	}

	private readonly Settings _settings;

	public FileCache(Settings settings)
	{
	}

	public Stream OpenCryptoWrite(string fileName, string? hash)
	{
		return null;
	}

	public Stream OpenWrite(string fileName, string? hash)
	{
		return null;
	}

	public Stream OpenCryptoRead(string fileName, string? hash)
	{
		return null;
	}

	public Stream OpenRead(string fileName, string? hash)
	{
		return null;
	}

	public bool HasFile(string fileName, string? hash)
	{
		return false;
	}

	public void Clear(IEnumerable<string> excludeHashes)
	{
	}

	private void SaveAes(string prefsKey, Aes aes)
	{
	}

	private Aes LoadAes(string prefsKey)
	{
		return null;
	}

	private string GetFilePath(string fileName, string? hash)
	{
		return null;
	}

	private string GetFilePrefsKey(string fileName, string? hash)
	{
		return null;
	}
}
