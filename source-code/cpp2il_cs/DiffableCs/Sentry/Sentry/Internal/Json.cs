namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class Json
{

	public static T Load(IFileSystem fileSystem, string filePath, Func<JsonElement, T> factory) { }

	public static T Parse(Byte[] json, Func<JsonElement, T> factory) { }

}

