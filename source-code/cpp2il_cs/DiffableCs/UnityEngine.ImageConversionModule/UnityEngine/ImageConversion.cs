namespace UnityEngine;

[Extension]
[NativeHeader("Modules/ImageConversion/ScriptBindings/ImageConversion.bindings.h")]
public static class ImageConversion
{

	[Extension]
	[NativeMethod(Name = "ImageConversionBindings::EncodeToEXR", IsFreeFunction = True, ThrowsException = True)]
	public static Byte[] EncodeToEXR(Texture2D tex, EXRFlags flags) { }

	[Extension]
	public static Byte[] EncodeToEXR(Texture2D tex) { }

	[Extension]
	[NativeMethod(Name = "ImageConversionBindings::EncodeToJPG", IsFreeFunction = True, ThrowsException = True)]
	public static Byte[] EncodeToJPG(Texture2D tex, int quality) { }

	[Extension]
	public static Byte[] EncodeToJPG(Texture2D tex) { }

	[Extension]
	[NativeMethod(Name = "ImageConversionBindings::EncodeToPNG", IsFreeFunction = True, ThrowsException = True)]
	public static Byte[] EncodeToPNG(Texture2D tex) { }

	[Extension]
	[NativeMethod(Name = "ImageConversionBindings::EncodeToTGA", IsFreeFunction = True, ThrowsException = True)]
	public static Byte[] EncodeToTGA(Texture2D tex) { }

	[Extension]
	[NativeMethod(Name = "ImageConversionBindings::LoadImage", IsFreeFunction = True)]
	public static bool LoadImage(Texture2D tex, Byte[] data, bool markNonReadable) { }

	[Extension]
	public static bool LoadImage(Texture2D tex, Byte[] data) { }

}

