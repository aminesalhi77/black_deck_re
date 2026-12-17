using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Modules/UI/Canvas.h")]
[RequireComponent(typeof(RectTransform))]
[NativeHeader("Modules/UI/UIStructs.h")]
[NativeHeader("Modules/UI/CanvasManager.h")]
[NativeClass("UI::Canvas")]
public sealed class Canvas : Behaviour
{
	public delegate void WillRenderCanvases();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static WillRenderCanvases m_preWillRenderCanvases;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static WillRenderCanvases m_willRenderCanvases;

	public RenderMode renderMode
	{
		get
		{
			return RenderMode.ScreenSpaceOverlay;
		}
		set
		{
		}
	}

	public bool isRootCanvas => false;

	public Rect pixelRect => default;

	public float scaleFactor
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float referencePixelsPerUnit
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool overridePixelPerfect
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool vertexColorAlwaysGammaSpace
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool pixelPerfect
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float planeDistance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int renderOrder => 0;

	public bool overrideSorting
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int sortingOrder
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int targetDisplay
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int sortingLayerID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int cachedSortingLayerValue => 0;

	public AdditionalCanvasShaderChannels additionalShaderChannels
	{
		get
		{
			return AdditionalCanvasShaderChannels.None;
		}
		set
		{
		}
	}

	public string sortingLayerName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Canvas rootCanvas => null;

	public Vector2 renderingDisplaySize => default;

	public StandaloneRenderResize updateRectTransformForStandalone
	{
		get
		{
			return StandaloneRenderResize.Enabled;
		}
		set
		{
		}
	}

	internal static Action<int> externBeginRenderOverlays { get; set; }

	internal static Action<int, int> externRenderOverlaysBefore { get; set; }

	internal static Action<int> externEndRenderOverlays { get; set; }

	[NativeProperty("Camera", false, TargetType.Function)]
	public Camera worldCamera
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[NativeProperty("SortingBucketNormalizedSize", false, TargetType.Function)]
	public float normalizedSortingGridSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[NativeProperty("SortingBucketNormalizedSize", false, TargetType.Function)]
	[Obsolete("Setting normalizedSize via a int is not supported. Please use normalizedSortingGridSize", false)]
	public int sortingGridNormalizedSize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static event WillRenderCanvases preWillRenderCanvases
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event WillRenderCanvases willRenderCanvases
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	[FreeFunction("UI::CanvasManager::SetExternalCanvasEnabled")]
	internal static void SetExternalCanvasEnabled(bool enabled)
	{
	}

	[Obsolete("Shared default material now used for text and general UI elements, call Canvas.GetDefaultCanvasMaterial()", false)]
	[FreeFunction("UI::GetDefaultUIMaterial")]
	public static Material GetDefaultCanvasTextMaterial()
	{
		return null;
	}

	[FreeFunction("UI::GetDefaultUIMaterial")]
	public static Material GetDefaultCanvasMaterial()
	{
		return null;
	}

	[FreeFunction("UI::GetETC1SupportedCanvasMaterial")]
	public static Material GetETC1SupportedCanvasMaterial()
	{
		return null;
	}

	internal void UpdateCanvasRectTransform(bool alignWithCamera)
	{
	}

	public static void ForceUpdateCanvases()
	{
	}

	[RequiredByNativeCode]
	private static void SendPreWillRenderCanvases()
	{
	}

	[RequiredByNativeCode]
	private static void SendWillRenderCanvases()
	{
	}

	[RequiredByNativeCode]
	private static void BeginRenderExtraOverlays(int displayIndex)
	{
	}

	[RequiredByNativeCode]
	private static void RenderExtraOverlaysBefore(int displayIndex, int sortingOrder)
	{
	}

	[RequiredByNativeCode]
	private static void EndRenderExtraOverlays(int displayIndex)
	{
	}

	[SpecialName]
	private void get_pixelRect_Injected(out Rect ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_renderingDisplaySize_Injected(out Vector2 ret)
	{
		ret = default;
	}
}
