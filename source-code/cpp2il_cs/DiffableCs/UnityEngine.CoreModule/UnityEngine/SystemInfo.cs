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
	public static float batteryLevel
	{
		 get { } //Length: 40
	}

	public static BatteryStatus batteryStatus
	{
		 get { } //Length: 40
	}

	public static CopyTextureSupport copyTextureSupport
	{
		 get { } //Length: 40
	}

	public static string deviceModel
	{
		 get { } //Length: 40
	}

	public static string deviceName
	{
		 get { } //Length: 40
	}

	public static DeviceType deviceType
	{
		 get { } //Length: 40
	}

	public static string deviceUniqueIdentifier
	{
		 get { } //Length: 40
	}

	public static FoveatedRenderingCaps foveatedRenderingCaps
	{
		 get { } //Length: 40
	}

	public static int graphicsDeviceID
	{
		 get { } //Length: 40
	}

	public static string graphicsDeviceName
	{
		 get { } //Length: 40
	}

	public static GraphicsDeviceType graphicsDeviceType
	{
		 get { } //Length: 40
	}

	public static string graphicsDeviceVendor
	{
		 get { } //Length: 40
	}

	public static int graphicsDeviceVendorID
	{
		 get { } //Length: 40
	}

	public static string graphicsDeviceVersion
	{
		 get { } //Length: 40
	}

	public static int graphicsMemorySize
	{
		 get { } //Length: 40
	}

	public static bool graphicsMultiThreaded
	{
		 get { } //Length: 40
	}

	public static int graphicsShaderLevel
	{
		 get { } //Length: 40
	}

	public static bool graphicsUVStartsAtTop
	{
		 get { } //Length: 40
	}

	public static bool hasDynamicUniformArrayIndexingInFragmentShaders
	{
		 get { } //Length: 40
	}

	public static bool hasHiddenSurfaceRemovalOnGPU
	{
		 get { } //Length: 40
	}

	public static long maxGraphicsBufferSize
	{
		 get { } //Length: 40
	}

	internal static int maxRenderTextureSize
	{
		internal get { } //Length: 40
	}

	public static int maxTextureSize
	{
		 get { } //Length: 40
	}

	public static NPOTSupport npotSupport
	{
		 get { } //Length: 40
	}

	public static string operatingSystem
	{
		 get { } //Length: 40
	}

	public static OperatingSystemFamily operatingSystemFamily
	{
		 get { } //Length: 40
	}

	public static int processorCount
	{
		 get { } //Length: 40
	}

	public static int processorFrequency
	{
		 get { } //Length: 40
	}

	public static string processorType
	{
		 get { } //Length: 40
	}

	public static RenderingThreadingMode renderingThreadingMode
	{
		 get { } //Length: 40
	}

	public static int supportedRenderTargetCount
	{
		 get { } //Length: 40
	}

	public static bool supports2DArrayTextures
	{
		 get { } //Length: 40
	}

	public static bool supports32bitsIndexBuffer
	{
		 get { } //Length: 40
	}

	public static bool supports3DRenderTextures
	{
		 get { } //Length: 40
	}

	public static bool supports3DTextures
	{
		 get { } //Length: 40
	}

	public static bool supportsAccelerometer
	{
		 get { } //Length: 40
	}

	public static bool supportsAudio
	{
		 get { } //Length: 40
	}

	public static bool supportsComputeShaders
	{
		 get { } //Length: 40
	}

	public static bool supportsCubemapArrayTextures
	{
		 get { } //Length: 40
	}

	public static bool supportsGeometryShaders
	{
		 get { } //Length: 40
	}

	public static bool supportsGraphicsFence
	{
		 get { } //Length: 40
	}

	public static bool supportsGyroscope
	{
		 get { } //Length: 40
	}

	public static bool supportsHardwareQuadTopology
	{
		 get { } //Length: 40
	}

	[Obsolete("supportsImageEffects always returns true, no need to call it")]
	public static bool supportsImageEffects
	{
		 get { } //Length: 8
	}

	public static bool supportsInstancing
	{
		 get { } //Length: 40
	}

	public static bool supportsLocationService
	{
		 get { } //Length: 40
	}

	public static bool supportsMotionVectors
	{
		 get { } //Length: 40
	}

	public static int supportsMultisampledTextures
	{
		 get { } //Length: 40
	}

	public static bool supportsMultiview
	{
		 get { } //Length: 40
	}

	public static bool supportsRawShadowDepthSampling
	{
		 get { } //Length: 40
	}

	public static bool supportsRayTracing
	{
		 get { } //Length: 40
	}

	public static bool supportsRenderTargetArrayIndexFromVertexShader
	{
		 get { } //Length: 40
	}

	[Obsolete("supportsRenderToCubemap always returns true, no need to call it")]
	public static bool supportsRenderToCubemap
	{
		 get { } //Length: 8
	}

	public static bool supportsSeparatedRenderTargetsBlend
	{
		 get { } //Length: 40
	}

	public static bool supportsShadows
	{
		 get { } //Length: 40
	}

	public static bool supportsSparseTextures
	{
		 get { } //Length: 40
	}

	public static int supportsTextureWrapMirrorOnce
	{
		 get { } //Length: 40
	}

	public static bool supportsVibration
	{
		 get { } //Length: 40
	}

	public static int systemMemorySize
	{
		 get { } //Length: 40
	}

	public static bool usesReversedZBuffer
	{
		 get { } //Length: 40
	}

	public static float get_batteryLevel() { }

	public static BatteryStatus get_batteryStatus() { }

	public static CopyTextureSupport get_copyTextureSupport() { }

	public static string get_deviceModel() { }

	public static string get_deviceName() { }

	public static DeviceType get_deviceType() { }

	public static string get_deviceUniqueIdentifier() { }

	public static FoveatedRenderingCaps get_foveatedRenderingCaps() { }

	public static int get_graphicsDeviceID() { }

	public static string get_graphicsDeviceName() { }

	public static GraphicsDeviceType get_graphicsDeviceType() { }

	public static string get_graphicsDeviceVendor() { }

	public static int get_graphicsDeviceVendorID() { }

	public static string get_graphicsDeviceVersion() { }

	public static int get_graphicsMemorySize() { }

	public static bool get_graphicsMultiThreaded() { }

	public static int get_graphicsShaderLevel() { }

	public static bool get_graphicsUVStartsAtTop() { }

	public static bool get_hasDynamicUniformArrayIndexingInFragmentShaders() { }

	public static bool get_hasHiddenSurfaceRemovalOnGPU() { }

	public static long get_maxGraphicsBufferSize() { }

	internal static int get_maxRenderTextureSize() { }

	public static int get_maxTextureSize() { }

	public static NPOTSupport get_npotSupport() { }

	public static string get_operatingSystem() { }

	public static OperatingSystemFamily get_operatingSystemFamily() { }

	public static int get_processorCount() { }

	public static int get_processorFrequency() { }

	public static string get_processorType() { }

	public static RenderingThreadingMode get_renderingThreadingMode() { }

	public static int get_supportedRenderTargetCount() { }

	public static bool get_supports2DArrayTextures() { }

	public static bool get_supports32bitsIndexBuffer() { }

	public static bool get_supports3DRenderTextures() { }

	public static bool get_supports3DTextures() { }

	public static bool get_supportsAccelerometer() { }

	public static bool get_supportsAudio() { }

	public static bool get_supportsComputeShaders() { }

	public static bool get_supportsCubemapArrayTextures() { }

	public static bool get_supportsGeometryShaders() { }

	public static bool get_supportsGraphicsFence() { }

	public static bool get_supportsGyroscope() { }

	public static bool get_supportsHardwareQuadTopology() { }

	public static bool get_supportsImageEffects() { }

	public static bool get_supportsInstancing() { }

	public static bool get_supportsLocationService() { }

	public static bool get_supportsMotionVectors() { }

	public static int get_supportsMultisampledTextures() { }

	public static bool get_supportsMultiview() { }

	public static bool get_supportsRawShadowDepthSampling() { }

	public static bool get_supportsRayTracing() { }

	public static bool get_supportsRenderTargetArrayIndexFromVertexShader() { }

	public static bool get_supportsRenderToCubemap() { }

	public static bool get_supportsSeparatedRenderTargetsBlend() { }

	public static bool get_supportsShadows() { }

	public static bool get_supportsSparseTextures() { }

	public static int get_supportsTextureWrapMirrorOnce() { }

	public static bool get_supportsVibration() { }

	public static int get_systemMemorySize() { }

	public static bool get_usesReversedZBuffer() { }

	[FreeFunction("systeminfo::GetBatteryLevel")]
	private static float GetBatteryLevel() { }

	[FreeFunction("systeminfo::GetBatteryStatus")]
	private static BatteryStatus GetBatteryStatus() { }

	[FreeFunction("ScriptingGraphicsCaps::GetCompatibleFormat")]
	public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, FormatUsage usage) { }

	[FreeFunction("ScriptingGraphicsCaps::GetCopyTextureSupport")]
	private static CopyTextureSupport GetCopyTextureSupport() { }

	[FreeFunction("systeminfo::GetDeviceModel")]
	private static string GetDeviceModel() { }

	[FreeFunction("systeminfo::GetDeviceName")]
	private static string GetDeviceName() { }

	[FreeFunction("systeminfo::GetDeviceType")]
	private static DeviceType GetDeviceType() { }

	[FreeFunction("systeminfo::GetDeviceUniqueIdentifier")]
	private static string GetDeviceUniqueIdentifier() { }

	[FreeFunction("ScriptingGraphicsCaps::GetFoveatedRenderingCaps")]
	private static FoveatedRenderingCaps GetFoveatedRenderingCaps() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceID")]
	private static int GetGraphicsDeviceID() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceName")]
	private static string GetGraphicsDeviceName() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceType")]
	private static GraphicsDeviceType GetGraphicsDeviceType() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendor")]
	private static string GetGraphicsDeviceVendor() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendorID")]
	private static int GetGraphicsDeviceVendorID() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVersion")]
	private static string GetGraphicsDeviceVersion() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsFormat")]
	public static GraphicsFormat GetGraphicsFormat(DefaultFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsMemorySize")]
	private static int GetGraphicsMemorySize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsMultiThreaded")]
	private static bool GetGraphicsMultiThreaded() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsShaderLevel")]
	private static int GetGraphicsShaderLevel() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsUVStartsAtTop")]
	private static bool GetGraphicsUVStartsAtTop() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxRenderTextureSize")]
	private static int GetMaxRenderTextureSize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxTextureSize")]
	private static int GetMaxTextureSize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetNPOTSupport")]
	private static NPOTSupport GetNPOTSupport() { }

	[FreeFunction("systeminfo::GetOperatingSystem")]
	private static string GetOperatingSystem() { }

	[FreeFunction("systeminfo::GetOperatingSystemFamily")]
	private static OperatingSystemFamily GetOperatingSystemFamily() { }

	[FreeFunction("systeminfo::GetPhysicalMemoryMB")]
	private static int GetPhysicalMemoryMB() { }

	[FreeFunction("systeminfo::GetProcessorCount")]
	private static int GetProcessorCount() { }

	[FreeFunction("systeminfo::GetProcessorFrequencyMHz")]
	private static int GetProcessorFrequencyMHz() { }

	[FreeFunction("systeminfo::GetProcessorType")]
	private static string GetProcessorType() { }

	[FreeFunction("ScriptingGraphicsCaps::GetRenderingThreadingMode")]
	private static RenderingThreadingMode GetRenderingThreadingMode() { }

	[FreeFunction("ScriptingGraphicsCaps::HasDynamicUniformArrayIndexingInFragmentShaders")]
	private static bool HasDynamicUniformArrayIndexingInFragmentShaders() { }

	[FreeFunction("ScriptingGraphicsCaps::HasHiddenSurfaceRemovalOnGPU")]
	private static bool HasHiddenSurfaceRemovalOnGPU() { }

	[FreeFunction("ScriptingGraphicsCaps::IsFormatSupported")]
	public static bool IsFormatSupported(GraphicsFormat format, FormatUsage usage) { }

	[FreeFunction]
	private static bool IsGyroAvailable() { }

	private static bool IsValidEnumValue(Enum value) { }

	[FreeFunction("ScriptingGraphicsCaps::MaxGraphicsBufferSize")]
	private static long MaxGraphicsBufferSize() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportedRenderTargetCount")]
	private static int SupportedRenderTargetCount() { }

	[FreeFunction("ScriptingGraphicsCaps::Supports2DArrayTextures")]
	private static bool Supports2DArrayTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::Supports32bitsIndexBuffer")]
	private static bool Supports32bitsIndexBuffer() { }

	[FreeFunction("ScriptingGraphicsCaps::Supports3DRenderTextures")]
	private static bool Supports3DRenderTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::Supports3DTextures")]
	private static bool Supports3DTextures() { }

	[FreeFunction("systeminfo::SupportsAccelerometer")]
	private static bool SupportsAccelerometer() { }

	[FreeFunction("systeminfo::SupportsAudio")]
	private static bool SupportsAudio() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsComputeShaders")]
	private static bool SupportsComputeShaders() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsCubemapArrayTextures")]
	private static bool SupportsCubemapArrayTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsGeometryShaders")]
	private static bool SupportsGeometryShaders() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsGPUFence")]
	private static bool SupportsGPUFence() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsHardwareQuadTopology")]
	private static bool SupportsHardwareQuadTopology() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsInstancing")]
	private static bool SupportsInstancing() { }

	[FreeFunction("systeminfo::SupportsLocationService")]
	private static bool SupportsLocationService() { }

	[FreeFunction("SupportsMotionVectors")]
	private static bool SupportsMotionVectors() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampledTextures")]
	private static int SupportsMultisampledTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultiview")]
	private static bool SupportsMultiview() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsRawShadowDepthSampling")]
	private static bool SupportsRawShadowDepthSampling() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsRayTracing")]
	private static bool SupportsRayTracing() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsRenderTargetArrayIndexFromVertexShader")]
	private static bool SupportsRenderTargetArrayIndexFromVertexShader() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsSeparatedRenderTargetsBlend")]
	private static bool SupportsSeparatedRenderTargetsBlend() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsShadows")]
	private static bool SupportsShadows() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsSparseTextures")]
	private static bool SupportsSparseTextures() { }

	public static bool SupportsTextureFormat(TextureFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsTextureFormat")]
	private static bool SupportsTextureFormatNative(TextureFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsTextureWrapMirrorOnce")]
	private static int SupportsTextureWrapMirrorOnce() { }

	[FreeFunction("systeminfo::SupportsVibration")]
	private static bool SupportsVibration() { }

	[FreeFunction("ScriptingGraphicsCaps::UsesReversedZBuffer")]
	private static bool UsesReversedZBuffer() { }

}

