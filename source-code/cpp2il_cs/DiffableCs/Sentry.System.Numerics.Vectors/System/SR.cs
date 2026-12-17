namespace System;

internal static class SR
{
	private static ResourceManager s_resourceManager; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly Type <ResourceType>k__BackingField; //Field offset: 0x8

	internal static string Arg_ArgumentOutOfRangeException
	{
		internal get { } //Length: 104
	}

	internal static string Arg_TypeNotSupported
	{
		internal get { } //Length: 104
	}

	private static ResourceManager ResourceManager
	{
		private get { } //Length: 240
	}

	internal static Type ResourceType
	{
		[CompilerGenerated]
		internal get { } //Length: 88
	}

	private static SR() { }

	internal static string Format(string resourceFormat, object p1) { }

	internal static string get_Arg_ArgumentOutOfRangeException() { }

	internal static string get_Arg_TypeNotSupported() { }

	private static ResourceManager get_ResourceManager() { }

	[CompilerGenerated]
	internal static Type get_ResourceType() { }

	internal static string GetResourceString(string resourceKey, string defaultString) { }

	private static bool UsingResourceKeys() { }

}

