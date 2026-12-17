using System;

namespace Sentry.Unity.Android;

internal interface ISentryJava
{
	bool IsEnabled(IJniExecutor jniExecutor, TimeSpan timeout);

	void Init(IJniExecutor jniExecutor, SentryUnityOptions options, TimeSpan timeout);

	string GetInstallationId(IJniExecutor jniExecutor);

	bool? CrashedLastRun(IJniExecutor jniExecutor);

	void Close(IJniExecutor jniExecutor);

	void WriteScope(IJniExecutor jniExecutor, int? GpuId, string? GpuName, string? GpuVendorName, int? GpuMemorySize, string? GpuNpotSupport, string? GpuVersion, string? GpuApiType, int? GpuMaxTextureSize, bool? GpuSupportsDrawCallInstancing, bool? GpuSupportsRayTracing, bool? GpuSupportsComputeShaders, bool? GpuSupportsGeometryShaders, string? GpuVendorId, bool? GpuMultiThreadedRendering, string? GpuGraphicsShaderLevel);

	bool IsSentryJavaPresent();
}
