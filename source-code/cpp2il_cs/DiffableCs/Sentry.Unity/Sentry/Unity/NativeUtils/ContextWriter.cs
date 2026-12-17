namespace Sentry.Unity.NativeUtils;

[Nullable(0)]
[NullableContext(2)]
internal static class ContextWriter
{

	internal static void WriteApp(string AppStartTime, string AppBuildType) { }

	internal static void WriteDevice(Nullable<Int32> DeviceProcessorCount, string DeviceCpuDescription, string DeviceTimezone, Nullable<Boolean> DeviceSupportsVibration, string DeviceName, Nullable<Boolean> DeviceSimulator, string DeviceDeviceUniqueIdentifier, string DeviceDeviceType, string DeviceModel, Nullable<Int64> DeviceMemorySize) { }

	internal static void WriteGpu(Nullable<Int32> GpuId, string GpuName, string GpuVendorName, Nullable<Int32> GpuMemorySize, string GpuNpotSupport, string GpuVersion, string GpuApiType, Nullable<Int32> GpuMaxTextureSize, Nullable<Boolean> GpuSupportsDrawCallInstancing, Nullable<Boolean> GpuSupportsRayTracing, Nullable<Boolean> GpuSupportsComputeShaders, Nullable<Boolean> GpuSupportsGeometryShaders, string GpuVendorId, Nullable<Boolean> GpuMultiThreadedRendering, string GpuGraphicsShaderLevel) { }

	internal static void WriteOS(string OperatingSystemRawDescription) { }

	internal static void WriteUnity(string EditorVersion, string UnityInstallMode, string UnityTargetFrameRate, string UnityCopyTextureSupport, string UnityRenderingThreadingMode) { }

}

