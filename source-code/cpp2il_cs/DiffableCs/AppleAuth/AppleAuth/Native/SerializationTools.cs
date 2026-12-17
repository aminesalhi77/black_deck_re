namespace AppleAuth.Native;

[Nullable(0)]
[NullableContext(1)]
internal static class SerializationTools
{

	internal static void FixSerializationForArray(ref T[] originalArray) { }

	internal static void FixSerializationForObject(ref T originalObject, bool hasOriginalObject) { }

	internal static void FixSerializationForString(ref string originalString) { }

	internal static Byte[] GetBytesFromBase64String(string base64String, string fieldName) { }

}

