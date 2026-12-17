namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public abstract class XmlHelper
{

	protected XmlHelper() { }

	public static T DeserializeFromByteArray(Byte[] data) { }

	public static T DeserializeFromFile(string filename, bool skipBOM = false) { }

	public static T DeserializeFromResource(string resourceName, bool skipBOM = true) { }

	public static T DeserializeFromString(string xmlAsString, bool skipBOM = true) { }

	public static Byte[] SerializeToByteArray(T obj) { }

	public static void SerializeToFile(T obj, string filename) { }

	public static string SerializeToString(T obj) { }

}

