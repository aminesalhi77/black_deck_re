//Type is in global namespace

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class EntryPointExtensions
{
	public static readonly Dictionary<TJEntryPoint, String> entryPointValues; //Field offset: 0x0

	private static EntryPointExtensions() { }

	[Extension]
	public static string GetValue(TJEntryPoint entryPoint) { }

}

