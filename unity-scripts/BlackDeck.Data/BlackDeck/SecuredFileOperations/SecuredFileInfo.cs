using System.Collections.Generic;

namespace BlackDeck.SecuredFileOperations;

public struct SecuredFileInfo
{
	public string Path { get; private set; } = null;

	public string Filename { get; private set; } = null;

	public string KeyKey { get; private set; } = null;

	public string KeyHash { get; private set; } = null;

	public string KeyDebugData { get; private set; } = null;

	public string TempPath => null;

	public string BackupPath => null;

	public SecuredFileInfo(string filePath)
	{
	}

	public string GetSavedKey()
	{
		return null;
	}

	public string GetSavedHash()
	{
		return null;
	}

	public void HashPresenceCheck()
	{
	}

	public static void DeleteFiles(IEnumerable<string> files)
	{
	}

	public static void DeleteCryptoData(IEnumerable<string> files)
	{
	}
}
