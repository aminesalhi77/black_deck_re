namespace Sentry.Unity.Android;

[NullableContext(1)]
internal interface ISentryJava
{

	public void Close(IJniExecutor jniExecutor) { }

	public Nullable<Boolean> CrashedLastRun(IJniExecutor jniExecutor) { }

	public string GetInstallationId(IJniExecutor jniExecutor) { }

	public void Init(IJniExecutor jniExecutor, SentryUnityOptions options, TimeSpan timeout) { }

	public bool IsEnabled(IJniExecutor jniExecutor, TimeSpan timeout) { }

	public bool IsSentryJavaPresent() { }

	[NullableContext(2)]
	public void WriteScope(IJniExecutor jniExecutor, Nullable<Int32> GpuId, string GpuName, string GpuVendorName, Nullable<Int32> GpuMemorySize, string GpuNpotSupport, string GpuVersion, string GpuApiType, Nullable<Int32> GpuMaxTextureSize, Nullable<Boolean> GpuSupportsDrawCallInstancing, Nullable<Boolean> GpuSupportsRayTracing, Nullable<Boolean> GpuSupportsComputeShaders, Nullable<Boolean> GpuSupportsGeometryShaders, string GpuVendorId, Nullable<Boolean> GpuMultiThreadedRendering, string GpuGraphicsShaderLevel) { }

}

