namespace System;

[Nullable(0)]
[NullableContext(1)]
internal static class SR
{
	private static readonly bool s_usingResourceKeys; //Field offset: 0x0
	private static ResourceManager s_resourceManager; //Field offset: 0x8

	[Nullable(0)]
	internal static ResourceManager ResourceManager
	{
		[NullableContext(0)]
		internal get { } //Length: 256
	}

	[Nullable(0)]
	internal static string UnexpectedNumberOfNamedParameters
	{
		[NullableContext(0)]
		internal get { } //Length: 100
	}

	private static SR() { }

	[NullableContext(2)]
	internal static string Format(string resourceFormat, object p1, object p2, object p3) { }

	[NullableContext(0)]
	internal static ResourceManager get_ResourceManager() { }

	[NullableContext(0)]
	internal static string get_UnexpectedNumberOfNamedParameters() { }

	internal static string GetResourceString(string resourceKey) { }

	private static bool UsingResourceKeys() { }

}

