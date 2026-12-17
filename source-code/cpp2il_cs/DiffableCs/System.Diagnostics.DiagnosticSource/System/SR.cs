namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys; //Field offset: 0x0
	private static ResourceManager s_resourceManager; //Field offset: 0x8

	internal static string ActivityNotStarted
	{
		internal get { } //Length: 100
	}

	internal static string ActivityStartAlreadyStarted
	{
		internal get { } //Length: 100
	}

	internal static string EndTimeNotUtc
	{
		internal get { } //Length: 100
	}

	internal static string KeyAlreadyExist
	{
		internal get { } //Length: 100
	}

	internal static string OperationNameInvalid
	{
		internal get { } //Length: 100
	}

	internal static ResourceManager ResourceManager
	{
		internal get { } //Length: 256
	}

	private static SR() { }

	internal static string Format(string resourceFormat, object p1) { }

	internal static string get_ActivityNotStarted() { }

	internal static string get_ActivityStartAlreadyStarted() { }

	internal static string get_EndTimeNotUtc() { }

	internal static string get_KeyAlreadyExist() { }

	internal static string get_OperationNameInvalid() { }

	internal static ResourceManager get_ResourceManager() { }

	internal static string GetResourceString(string resourceKey) { }

	private static bool UsingResourceKeys() { }

}

