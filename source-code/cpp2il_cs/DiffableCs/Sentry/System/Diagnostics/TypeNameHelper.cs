namespace System.Diagnostics;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class TypeNameHelper
{
	[NullableContext(0)]
	private struct DisplayNameOptions
	{
		[CompilerGenerated]
		private readonly bool <FullName>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly bool <IncludeGenericParameterNames>k__BackingField; //Field offset: 0x1

		public bool FullName
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public bool IncludeGenericParameterNames
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public DisplayNameOptions(bool fullName, bool includeGenericParameterNames) { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool get_FullName() { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool get_IncludeGenericParameterNames() { }

	}

	public static readonly Dictionary<Type, String> BuiltInTypeNames; //Field offset: 0x0
	public static readonly Dictionary<String, String> FSharpTypeNames; //Field offset: 0x8

	private static TypeNameHelper() { }

	[Extension]
	public static StringBuilder AppendTypeDisplayName(StringBuilder builder, Type type, bool fullName = true, bool includeGenericParameterNames = false) { }

	public static string GetTypeDisplayName(Type type, bool fullName = true, bool includeGenericParameterNames = false) { }

	public static string GetTypeNameForGenericType(Type type) { }

	private static void ProcessArrayType(StringBuilder builder, Type type, DisplayNameOptions options) { }

	private static void ProcessGenericType(StringBuilder builder, Type type, Type[] genericArguments, int length, DisplayNameOptions options) { }

	private static void ProcessType(StringBuilder builder, Type type, DisplayNameOptions options) { }

}

