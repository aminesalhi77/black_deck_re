namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys; //Field offset: 0x0
	private static ResourceManager s_resourceManager; //Field offset: 0x8

	internal static ResourceManager ResourceManager
	{
		internal get { } //Length: 256
	}

	internal static string TextEncoderDoesNotImplementMaxOutputCharsPerInputChar
	{
		internal get { } //Length: 100
	}

	private static SR() { }

	internal static ResourceManager get_ResourceManager() { }

	internal static string get_TextEncoderDoesNotImplementMaxOutputCharsPerInputChar() { }

	internal static string GetResourceString(string resourceKey) { }

	private static bool UsingResourceKeys() { }

}

