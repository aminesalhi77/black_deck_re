using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Graphics/WindowLayout.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[StaticAccessor("GetScreenManager()", StaticAccessorType.Dot)]
[NativeHeader("Runtime/Graphics/ScreenManager.h")]
public sealed class Screen
{
	public static int width
	{
		[NativeMethod(Name = "GetWidth", IsThreadSafe = true)]
		get
		{
			return 0;
		}
	}

	public static int height
	{
		[NativeMethod(Name = "GetHeight", IsThreadSafe = true)]
		get
		{
			return 0;
		}
	}

	public static float dpi
	{
		[NativeName("GetDPI")]
		get
		{
			return 0f;
		}
	}

	public static ScreenOrientation orientation => ScreenOrientation.Unknown;

	[NativeProperty("ScreenTimeout")]
	public static int sleepTimeout
	{
		set
		{
		}
	}

	public static Resolution currentResolution => default;

	public static bool fullScreen
	{
		[NativeName("IsFullscreen")]
		get
		{
			return false;
		}
	}

	public static FullScreenMode fullScreenMode
	{
		[NativeName("GetFullscreenMode")]
		get
		{
			return FullScreenMode.ExclusiveFullScreen;
		}
	}

	public static Rect safeArea => default;

	private static ScreenOrientation GetScreenOrientation()
	{
		return ScreenOrientation.Unknown;
	}

	[SpecialName]
	private static void get_currentResolution_Injected(out Resolution ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void get_safeArea_Injected(out Rect ret)
	{
		ret = default;
	}
}
