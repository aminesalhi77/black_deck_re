namespace UnityEngine;

[NativeHeader("Runtime/Camera/RenderSettings.h")]
[NativeHeader("Runtime/Graphics/QualitySettingsTypes.h")]
[StaticAccessor("GetRenderSettings()", StaticAccessorType::Dot (0))]
public sealed class RenderSettings : object
{

	public static SphericalHarmonicsL2 ambientProbe
	{
		[NativeMethod("GetFinalAmbientProbe")]
		 get { } //Length: 108
	}

	[NativeMethod("GetFinalAmbientProbe")]
	public static SphericalHarmonicsL2 get_ambientProbe() { }

	private static void get_ambientProbe_Injected(out SphericalHarmonicsL2 ret) { }

}

