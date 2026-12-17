namespace Sentry.Unity.Android;

[Nullable(0)]
[NullableContext(1)]
internal class NativeContextWriter : ContextWriter
{
	private readonly IJniExecutor _jniExecutor; //Field offset: 0x10
	private readonly ISentryJava _sentryJava; //Field offset: 0x18

	public NativeContextWriter(IJniExecutor jniExecutor, ISentryJava sentryJava) { }

	[NullableContext(2)]
	protected virtual void WriteScope(string AppStartTime, string AppBuildType, string OperatingSystemRawDescription, Nullable<Int32> DeviceProcessorCount, string DeviceCpuDescription, string DeviceTimezone, Nullable<Boolean> DeviceSupportsVibration, string DeviceName, Nullable<Boolean> DeviceSimulator, string DeviceDeviceUniqueIdentifier, string DeviceDeviceType, string DeviceModel, Nullable<Int64> DeviceMemorySize, Nullable<Int32> GpuId, string GpuName, string GpuVendorName, Nullable<Int32> GpuMemorySize, string GpuNpotSupport, string GpuVersion, string GpuApiType, Nullable<Int32> GpuMaxTextureSize, Nullable<Boolean> GpuSupportsDrawCallInstancing, Nullable<Boolean> GpuSupportsRayTracing, Nullable<Boolean> GpuSupportsComputeShaders, Nullable<Boolean> GpuSupportsGeometryShaders, string GpuVendorId, Nullable<Boolean> GpuMultiThreadedRendering, string GpuGraphicsShaderLevel, string EditorVersion, string UnityInstallMode, string UnityTargetFrameRate, string UnityCopyTextureSupport, string UnityRenderingThreadingMode) { }

}

