using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;

namespace UnityEngine;

[StaticAccessor("GetRenderSettings()", StaticAccessorType.Dot)]
[NativeHeader("Runtime/Camera/RenderSettings.h")]
[NativeHeader("Runtime/Graphics/QualitySettingsTypes.h")]
public sealed class RenderSettings : Object
{
	public static SphericalHarmonicsL2 ambientProbe
	{
		[NativeMethod("GetFinalAmbientProbe")]
		get
		{
			return default;
		}
	}

	[SpecialName]
	private static void get_ambientProbe_Injected(out SphericalHarmonicsL2 ret)
	{
		ret = default;
	}
}
