namespace Crosstales.Common.Util;

public abstract class XmlHelper
{
	public static void SerializeToFile<T>(T obj, string filename) where T : notnull
	{
	}

	public static string SerializeToString<T>(T obj) where T : notnull
	{
		return null;
	}

	public static byte[] SerializeToByteArray<T>(T obj) where T : notnull
	{
		return null;
	}

	public static T DeserializeFromFile<T>(string filename, bool skipBOM = false) where T : notnull
	{
		return default;
	}

	public static T DeserializeFromString<T>(string xmlAsString, bool skipBOM = true) where T : notnull
	{
		return default;
	}

	public static T DeserializeFromByteArray<T>(byte[] data) where T : notnull
	{
		return default;
	}

	public static T DeserializeFromResource<T>(string resourceName, bool skipBOM = true) where T : notnull
	{
		return default;
	}
}
