namespace Sentry.Unity.Android;

internal class NativeContextWriter : ContextWriter
{
	private readonly IJniExecutor _jniExecutor;

	private readonly ISentryJava _sentryJava;

	public NativeContextWriter(IJniExecutor jniExecutor, ISentryJava sentryJava)
	{
	}

	protected override void WriteScope(string? AppStartTime, string? AppBuildType, string? OperatingSystemRawDescription, int? DeviceProcessorCount, string? DeviceCpuDescription, string? DeviceTimezone, bool? DeviceSupportsVibration, string? DeviceName, bool? DeviceSimulator, string? DeviceDeviceUniqueIdentifier, string? DeviceDeviceType, string? DeviceModel, long? DeviceMemorySize, int? GpuId, string? GpuName, string? GpuVendorName, int? GpuMemorySize, string? GpuNpotSupport, string? GpuVersion, string? GpuApiType, int? GpuMaxTextureSize, bool? GpuSupportsDrawCallInstancing, bool? GpuSupportsRayTracing, bool? GpuSupportsComputeShaders, bool? GpuSupportsGeometryShaders, string? GpuVendorId, bool? GpuMultiThreadedRendering, string? GpuGraphicsShaderLevel, string? EditorVersion, string? UnityInstallMode, string? UnityTargetFrameRate, string? UnityCopyTextureSupport, string? UnityRenderingThreadingMode)
	{
	}
}
