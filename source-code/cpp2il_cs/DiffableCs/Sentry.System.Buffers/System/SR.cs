namespace System;

internal static class SR
{
	private static ResourceManager s_resourceManager; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly Type <ResourceType>k__BackingField; //Field offset: 0x8

	internal static string ArgumentException_BufferNotFromPool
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

	internal static string get_ArgumentException_BufferNotFromPool() { }

	private static ResourceManager get_ResourceManager() { }

	[CompilerGenerated]
	internal static Type get_ResourceType() { }

	internal static string GetResourceString(string resourceKey, string defaultString) { }

}

