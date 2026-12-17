//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public static class ConsoleProDebug
{

	public static void Clear() { }

	public static void LogAsType(string inLog, string inTypeName, object inContext = null) { }

	public static void LogToFilter(string inLog, string inFilterName, object inContext = null) { }

	public static void Search(string inText) { }

	public static void Watch(string inName, string inValue) { }

}

