namespace AppleAuth.Native;

internal static class SerializationTools
{
	internal static void FixSerializationForString(ref string originalString)
	{
	}

	internal static void FixSerializationForArray<T>(ref T[] originalArray) where T : notnull
	{
	}

	internal static void FixSerializationForObject<T>(ref T originalObject, bool hasOriginalObject) where T : notnull
	{
	}

	internal static byte[] GetBytesFromBase64String(string base64String, string fieldName)
	{
		return null;
	}
}
