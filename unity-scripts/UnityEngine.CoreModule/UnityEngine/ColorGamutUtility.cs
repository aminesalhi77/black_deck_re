using UnityEngine.Bindings;

namespace UnityEngine;

public class ColorGamutUtility
{
	[FreeFunction(IsThreadSafe = true)]
	public static ColorPrimaries GetColorPrimaries(ColorGamut gamut)
	{
		return ColorPrimaries.Rec709;
	}

	[FreeFunction(IsThreadSafe = true)]
	public static WhitePoint GetWhitePoint(ColorGamut gamut)
	{
		return WhitePoint.D65;
	}

	[FreeFunction(IsThreadSafe = true)]
	public static TransferFunction GetTransferFunction(ColorGamut gamut)
	{
		return TransferFunction.sRGB;
	}
}
