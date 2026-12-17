using System;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine;

[NativeHeader("Runtime/Misc/SystemInfo.h")]
[NativeHeader("Runtime/Shaders/GraphicsCapsScriptBindings.h")]
[NativeHeader("Runtime/Camera/RenderLoops/MotionVectorRenderLoop.h")]
[NativeHeader("Runtime/Input/GetInput.h")]
[NativeHeader("Runtime/Graphics/GraphicsFormatUtility.bindings.h")]
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
public sealed class SystemInfo
{
	[NativeProperty]
	public static float batteryLevel => 0f;

	public static BatteryStatus batteryStatus => BatteryStatus.Unknown;

	public static string operatingSystem => null;

	public static OperatingSystemFamily operatingSystemFamily => OperatingSystemFamily.Other;

	public static string processorType => null;

	public static int processorFrequency => 0;

	public static int processorCount => 0;

	public static int systemMemorySize => 0;

	public static string deviceUniqueIdentifier => null;

	public static string deviceName => null;

	public static string deviceModel => null;

	public static bool supportsAccelerometer => false;

	public static bool supportsGyroscope => false;

	public static bool supportsLocationService => false;

	public static bool supportsVibration => false;

	public static bool supportsAudio => false;

	public static DeviceType deviceType => DeviceType.Unknown;

	public static int graphicsMemorySize => 0;

	public static string graphicsDeviceName => null;

	public static string graphicsDeviceVendor => null;

	public static int graphicsDeviceID => 0;

	public static int graphicsDeviceVendorID => 0;

	public static GraphicsDeviceType graphicsDeviceType => GraphicsDeviceType.OpenGL2;

	public static bool graphicsUVStartsAtTop => false;

	public static string graphicsDeviceVersion => null;

	public static int graphicsShaderLevel => 0;

	public static bool graphicsMultiThreaded => false;

	public static RenderingThreadingMode renderingThreadingMode => RenderingThreadingMode.Direct;

	public static FoveatedRenderingCaps foveatedRenderingCaps => FoveatedRenderingCaps.None;

	public static bool hasHiddenSurfaceRemovalOnGPU => false;

	public static bool hasDynamicUniformArrayIndexingInFragmentShaders => false;

	public static bool supportsShadows => false;

	public static bool supportsRawShadowDepthSampling => false;

	public static bool supportsMotionVectors => false;

	[Obsolete("supportsRenderToCubemap always returns true, no need to call it")]
	public static bool supportsRenderToCubemap => false;

	[Obsolete("supportsImageEffects always returns true, no need to call it")]
	public static bool supportsImageEffects => false;

	public static bool supports3DTextures => false;

	public static bool supports2DArrayTextures => false;

	public static bool supports3DRenderTextures => false;

	public static bool supportsCubemapArrayTextures => false;

	public static CopyTextureSupport copyTextureSupport => CopyTextureSupport.None;

	public static bool supportsComputeShaders => false;

	public static bool supportsGeometryShaders => false;

	public static bool supportsRenderTargetArrayIndexFromVertexShader => false;

	public static bool supportsInstancing => false;

	public static bool supportsHardwareQuadTopology => false;

	public static bool supports32bitsIndexBuffer => false;

	public static bool supportsSparseTextures => false;

	public static int supportedRenderTargetCount => 0;

	public static bool supportsSeparatedRenderTargetsBlend => false;

	public static int supportsMultisampledTextures => 0;

	public static int supportsTextureWrapMirrorOnce => 0;

	public static bool usesReversedZBuffer => false;

	public static NPOTSupport npotSupport => NPOTSupport.None;

	public static int maxTextureSize => 0;

	internal static int maxRenderTextureSize => 0;

	public static bool supportsGraphicsFence => false;

	public static bool supportsRayTracing => false;

	public static long maxGraphicsBufferSize => 0L;

	public static bool supportsMultiview => false;

	private static bool IsValidEnumValue(Enum value)
	{
		return false;
	}

	public static bool SupportsTextureFormat(TextureFormat format)
	{
		return false;
	}

	[FreeFunction("systeminfo::GetBatteryLevel")]
	private static float GetBatteryLevel()
	{
		return 0f;
	}

	[FreeFunction("systeminfo::GetBatteryStatus")]
	private static BatteryStatus GetBatteryStatus()
	{
		return BatteryStatus.Unknown;
	}

	[FreeFunction("systeminfo::GetOperatingSystem")]
	private static string GetOperatingSystem()
	{
		return null;
	}

	[FreeFunction("systeminfo::GetOperatingSystemFamily")]
	private static OperatingSystemFamily GetOperatingSystemFamily()
	{
		return OperatingSystemFamily.Other;
	}

	[FreeFunction("systeminfo::GetProcessorType")]
	private static string GetProcessorType()
	{
		return null;
	}

	[FreeFunction("systeminfo::GetProcessorFrequencyMHz")]
	private static int GetProcessorFrequencyMHz()
	{
		return 0;
	}

	[FreeFunction("systeminfo::GetProcessorCount")]
	private static int GetProcessorCount()
	{
		return 0;
	}

	[FreeFunction("systeminfo::GetPhysicalMemoryMB")]
	private static int GetPhysicalMemoryMB()
	{
		return 0;
	}

	[FreeFunction("systeminfo::GetDeviceUniqueIdentifier")]
	private static string GetDeviceUniqueIdentifier()
	{
		return null;
	}

	[FreeFunction("systeminfo::GetDeviceName")]
	private static string GetDeviceName()
	{
		return null;
	}

	[FreeFunction("systeminfo::GetDeviceModel")]
	private static string GetDeviceModel()
	{
		return null;
	}

	[FreeFunction("systeminfo::SupportsAccelerometer")]
	private static bool SupportsAccelerometer()
	{
		return false;
	}

	[FreeFunction]
	private static bool IsGyroAvailable()
	{
		return false;
	}

	[FreeFunction("systeminfo::SupportsLocationService")]
	private static bool SupportsLocationService()
	{
		return false;
	}

	[FreeFunction("systeminfo::SupportsVibration")]
	private static bool SupportsVibration()
	{
		return false;
	}

	[FreeFunction("systeminfo::SupportsAudio")]
	private static bool SupportsAudio()
	{
		return false;
	}

	[FreeFunction("systeminfo::GetDeviceType")]
	private static DeviceType GetDeviceType()
	{
		return DeviceType.Unknown;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsMemorySize")]
	private static int GetGraphicsMemorySize()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceName")]
	private static string GetGraphicsDeviceName()
	{
		return null;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendor")]
	private static string GetGraphicsDeviceVendor()
	{
		return null;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceID")]
	private static int GetGraphicsDeviceID()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendorID")]
	private static int GetGraphicsDeviceVendorID()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceType")]
	private static GraphicsDeviceType GetGraphicsDeviceType()
	{
		return GraphicsDeviceType.OpenGL2;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsUVStartsAtTop")]
	private static bool GetGraphicsUVStartsAtTop()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVersion")]
	private static string GetGraphicsDeviceVersion()
	{
		return null;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsShaderLevel")]
	private static int GetGraphicsShaderLevel()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsMultiThreaded")]
	private static bool GetGraphicsMultiThreaded()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetRenderingThreadingMode")]
	private static RenderingThreadingMode GetRenderingThreadingMode()
	{
		return RenderingThreadingMode.Direct;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetFoveatedRenderingCaps")]
	private static FoveatedRenderingCaps GetFoveatedRenderingCaps()
	{
		return FoveatedRenderingCaps.None;
	}

	[FreeFunction("ScriptingGraphicsCaps::HasHiddenSurfaceRemovalOnGPU")]
	private static bool HasHiddenSurfaceRemovalOnGPU()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::HasDynamicUniformArrayIndexingInFragmentShaders")]
	private static bool HasDynamicUniformArrayIndexingInFragmentShaders()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsShadows")]
	private static bool SupportsShadows()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsRawShadowDepthSampling")]
	private static bool SupportsRawShadowDepthSampling()
	{
		return false;
	}

	[FreeFunction("SupportsMotionVectors")]
	private static bool SupportsMotionVectors()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::Supports3DTextures")]
	private static bool Supports3DTextures()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::Supports2DArrayTextures")]
	private static bool Supports2DArrayTextures()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::Supports3DRenderTextures")]
	private static bool Supports3DRenderTextures()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsCubemapArrayTextures")]
	private static bool SupportsCubemapArrayTextures()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetCopyTextureSupport")]
	private static CopyTextureSupport GetCopyTextureSupport()
	{
		return CopyTextureSupport.None;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsComputeShaders")]
	private static bool SupportsComputeShaders()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsGeometryShaders")]
	private static bool SupportsGeometryShaders()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsRenderTargetArrayIndexFromVertexShader")]
	private static bool SupportsRenderTargetArrayIndexFromVertexShader()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsInstancing")]
	private static bool SupportsInstancing()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsHardwareQuadTopology")]
	private static bool SupportsHardwareQuadTopology()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::Supports32bitsIndexBuffer")]
	private static bool Supports32bitsIndexBuffer()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsSparseTextures")]
	private static bool SupportsSparseTextures()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportedRenderTargetCount")]
	private static int SupportedRenderTargetCount()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsSeparatedRenderTargetsBlend")]
	private static bool SupportsSeparatedRenderTargetsBlend()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampledTextures")]
	private static int SupportsMultisampledTextures()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsTextureWrapMirrorOnce")]
	private static int SupportsTextureWrapMirrorOnce()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::UsesReversedZBuffer")]
	private static bool UsesReversedZBuffer()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsTextureFormat")]
	private static bool SupportsTextureFormatNative(TextureFormat format)
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetNPOTSupport")]
	private static NPOTSupport GetNPOTSupport()
	{
		return NPOTSupport.None;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetMaxTextureSize")]
	private static int GetMaxTextureSize()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetMaxRenderTextureSize")]
	private static int GetMaxRenderTextureSize()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsGPUFence")]
	private static bool SupportsGPUFence()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsRayTracing")]
	private static bool SupportsRayTracing()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::MaxGraphicsBufferSize")]
	private static long MaxGraphicsBufferSize()
	{
		return 0L;
	}

	[FreeFunction("ScriptingGraphicsCaps::IsFormatSupported")]
	public static bool IsFormatSupported(GraphicsFormat format, FormatUsage usage)
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetCompatibleFormat")]
	public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, FormatUsage usage)
	{
		return GraphicsFormat.None;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsFormat")]
	public static GraphicsFormat GetGraphicsFormat(DefaultFormat format)
	{
		return GraphicsFormat.None;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultiview")]
	private static bool SupportsMultiview()
	{
		return false;
	}
}
